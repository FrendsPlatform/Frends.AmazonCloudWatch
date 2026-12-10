using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using Frends.AmazonCloudWatch.RunLogsInsightsQuery.Definitions;
using Frends.AmazonCloudWatch.RunLogsInsightsQuery.Enums;
using Frends.AmazonCloudWatch.RunLogsInsightsQuery.Helpers;
using Frends.AmazonCloudWatch.RunLogsInsightsQuery.Tests.Helpers;
using Newtonsoft.Json.Linq;
using NSubstitute;
using NUnit.Framework;
using InvalidOperationException = System.InvalidOperationException;
using ValidationException = System.ComponentModel.DataAnnotations.ValidationException;

namespace Frends.AmazonCloudWatch.RunLogsInsightsQuery.Tests;

[TestFixture]
internal class UnitTests
{
    [Test]
    public async Task ShouldReturnRowsAndStatisticsWhenQueryCompletes()
    {
        var fake = Fake(Running(), Complete(2));

        var result = await Run(ValidInput(), fake);
        var rows = (JArray)result.Rows;

        Assert.That(result.Success, Is.True);
        Assert.That(result.QueryId, Is.EqualTo(FakeClient.QueryId));
        Assert.That(rows, Has.Count.EqualTo(2));
        Assert.That(rows[0]["@message"]?.ToString(), Is.EqualTo("msg0"));
        Assert.That(rows[0]["@timestamp"]?.ToString(), Is.EqualTo("2025-01-31 12:00:00.000"));
        Assert.That(((JObject)rows[0]).ContainsKey("@ptr"), Is.False);
        Assert.That(result.Statistics.RecordsMatched, Is.EqualTo(2));
        Assert.That(result.Statistics.RecordsScanned, Is.EqualTo(100));
        Assert.That(result.Statistics.BytesScanned, Is.EqualTo(2048));
        Assert.That(result.Statistics.LogGroupsScanned, Is.EqualTo(1));
        Assert.That(result.Error, Is.Null);
        Assert.That(fake.ResultRequests, Has.Count.EqualTo(2));
        Assert.That(fake.ResultRequests.Select(r => r.QueryId), Is.All.EqualTo(FakeClient.QueryId));
        Assert.That(fake.StopRequests, Is.Empty);
    }

    [Test]
    public async Task ShouldBuildStartQueryRequest()
    {
        var fake = Fake(Complete(0));
        var input = ValidInput(50);
        input.LogGroupNames = [" /group-a ", "arn:aws:logs:eu-north-1:123456789012:log-group:/group-b"];

        await Run(input, fake);
        var request = fake.StartRequests.Single();

        Assert.That(request.QueryString, Is.EqualTo(input.QueryString));
        Assert.That(request.QueryLanguage, Is.EqualTo(QueryLanguage.CWLI));
        Assert.That(request.LogGroupIdentifiers, Is.EqualTo(new[] { "/group-a", "arn:aws:logs:eu-north-1:123456789012:log-group:/group-b" }));
        Assert.That(request.Limit, Is.EqualTo(50));
    }

    [Test]
    public async Task ShouldTreatUnspecifiedTimesAsUtcAndConvertLocalTimes()
    {
        var fake = Fake(Complete(0));
        var input = ValidInput();
        input.StartTime = new DateTime(2025, 1, 31, 12, 0, 0, 500, DateTimeKind.Unspecified);
        var localEnd = new DateTime(2025, 1, 31, 14, 0, 0, DateTimeKind.Local);
        input.EndTime = localEnd;

        await Run(input, fake);
        var request = fake.StartRequests.Single();

        Assert.That(request.StartTime, Is.EqualTo(new DateTimeOffset(2025, 1, 31, 12, 0, 0, TimeSpan.Zero).ToUnixTimeSeconds()));
        Assert.That(request.EndTime, Is.EqualTo(new DateTimeOffset(localEnd.ToUniversalTime()).ToUnixTimeSeconds()));
    }

    [Test]
    public async Task ShouldFollowPaginationUntilLimitIsReached()
    {
        var fake = Fake(Complete(2, "t1"), Complete(2, "t2"), Complete(2, "t3"));

        var result = await Run(ValidInput(5), fake);

        Assert.That(result.Success, Is.True);
        Assert.That((JArray)result.Rows, Has.Count.EqualTo(5));
        Assert.That(fake.ResultRequests, Has.Count.EqualTo(3));
        Assert.That(fake.ResultRequests[0].NextToken, Is.Null);
        Assert.That(fake.ResultRequests[1].NextToken, Is.EqualTo("t1"));
        Assert.That(fake.ResultRequests[2].NextToken, Is.EqualTo("t2"));
    }

    [Test]
    public async Task ShouldStopWhenTokenDoesNotChange()
    {
        var fake = Fake(Complete(2, "t1"), Complete(1, "t1"));

        var result = await Run(ValidInput(), fake);

        Assert.That((JArray)result.Rows, Has.Count.EqualTo(3));
        Assert.That(fake.ResultRequests, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task ShouldReturnEmptyRowsAndZeroStatisticsWhenNothingMatches()
    {
        var response = Complete(0);
        response.Statistics = null;
        var fake = Fake(response);

        var result = await Run(ValidInput(), fake);

        Assert.That(result.Success, Is.True);
        Assert.That((JArray)result.Rows, Is.Empty);
        Assert.That(result.Statistics, Is.Not.Null);
        Assert.That(result.Statistics.RecordsMatched, Is.Zero);
        Assert.That(result.Statistics.RecordsScanned, Is.Zero);
    }

    [Test]
    public async Task ShouldStopQueryAndFailWhenTimeoutIsReached()
    {
        var fake = Fake(Running());
        var options = new Options
        {
            TimeoutSeconds = 1,
            PollingIntervalMilliseconds = 200,
            ThrowErrorOnFailure = false,
        };

        var result = await Run(ValidInput(), fake, options);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.AdditionalInfo, Is.TypeOf<TimeoutException>());
        Assert.That(result.Error.Message, Does.Contain(FakeClient.QueryId));
        Assert.That(fake.StopRequests, Has.Count.EqualTo(1));
        Assert.That(fake.StopRequests[0].QueryId, Is.EqualTo(FakeClient.QueryId));
    }

    [Test]
    public void ShouldStopQueryAndRethrowWhenCancelledDuringPolling()
    {
        var fake = Fake(Running());
        using var cts = new CancellationTokenSource();

        // Cancel right after the query has been started, so the test does not depend on timing.
        fake.Client.GetQueryResultsAsync(Arg.Any<GetQueryResultsRequest>(), Arg.Any<CancellationToken>())
            .Returns(_ =>
            {
                cts.Cancel();
                return Task.FromResult(Running());
            });
        var options = new Options
        {
            PollingIntervalMilliseconds = 200,
            ThrowErrorOnFailure = false,
        };

        Assert.CatchAsync<OperationCanceledException>(() => AmazonCloudWatch.Execute(
            ValidInput(),
            new Connection(),
            options,
            _ => fake.Client,
            cts.Token));
        Assert.That(fake.StopRequests, Has.Count.EqualTo(1));
    }

    [Test]
    public void ShouldSkipPointerAndEmptyFieldsWhenMappingRow()
    {
        var row = ResultMapper.MapRow(
        [
            new ResultField { Field = "@message", Value = "hello" },
            new ResultField { Field = "@ptr", Value = "pointer" },
            new ResultField { Field = string.Empty, Value = "ignored" },
            null,
        ]);

        Assert.That(row.Properties().Select(p => p.Name), Is.EqualTo(new[] { "@message" }));
        Assert.That(row["@message"]?.ToString(), Is.EqualTo("hello"));
    }

    private static Input ValidInput(int limit = 100) => new()
    {
        QueryString = "fields @timestamp, @message",
        LogGroupNames = ["/group"],
        StartTime = new DateTime(2025, 1, 31, 12, 0, 0, DateTimeKind.Utc),
        EndTime = new DateTime(2025, 1, 31, 13, 0, 0, DateTimeKind.Utc),
        Limit = limit,
    };

    private static GetQueryResultsResponse Running() => new() { Status = QueryStatus.Running };

    private static GetQueryResultsResponse Complete(int count, string nextToken = null) => new()
    {
        Status = QueryStatus.Complete,
        Results =
        [
            .. Enumerable.Range(0, count).Select(i => new List<ResultField>
            {
                new() { Field = "@timestamp", Value = "2025-01-31 12:00:00.000" },
                new() { Field = "@message", Value = $"msg{i}" },
                new() { Field = "@ptr", Value = $"ptr{i}" },
            }),
        ],
        Statistics = new Amazon.CloudWatchLogs.Model.QueryStatistics
        {
            RecordsMatched = count,
            RecordsScanned = 100,
            BytesScanned = 2048,
            LogGroupsScanned = 1,
        },
        NextToken = nextToken,
    };

    private static Task<Result> Run(Input input, FakeClient fake, Options options = null) => AmazonCloudWatch.Execute(
        input,
        new Connection(),
        options ?? new Options { PollingIntervalMilliseconds = 200 },
        _ => fake.Client,
        CancellationToken.None);

    private static FakeClient Fake(params GetQueryResultsResponse[] responses) => new(responses);

    private static IAmazonCloudWatchLogs Throwing(Exception error)
    {
        var client = Substitute.For<IAmazonCloudWatchLogs>();
        client.StartQueryAsync(Arg.Any<StartQueryRequest>(), Arg.Any<CancellationToken>())
            .Returns<Task<StartQueryResponse>>(_ => throw error);
        return client;
    }
}
