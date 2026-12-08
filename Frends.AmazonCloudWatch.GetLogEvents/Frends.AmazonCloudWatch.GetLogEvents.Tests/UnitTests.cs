using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using Frends.AmazonCloudWatch.GetLogEvents.Definitions;
using Frends.AmazonCloudWatch.GetLogEvents.Enums;
using Frends.AmazonCloudWatch.GetLogEvents.Helpers;
using Frends.AmazonCloudWatch.GetLogEvents.Tests.Helpers;
using NSubstitute;
using NUnit.Framework;

namespace Frends.AmazonCloudWatch.GetLogEvents.Tests;

[TestFixture]
internal class UnitTests
{
    [Test]
    public async Task ShouldFollowPaginationUntilLimitIsReached()
    {
        var fake = Fake(Page(2, "t1"), Page(2, "t2"), Page(2, "t3"));

        var result = await Run(ValidInput(5), fake);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Events, Has.Length.EqualTo(5));
        Assert.That(fake.Requests, Has.Count.EqualTo(3));
        Assert.That(fake.Requests[0].NextToken, Is.Null);
        Assert.That(fake.Requests[1].NextToken, Is.EqualTo("t1"));
        Assert.That(fake.Requests[2].Limit, Is.EqualTo(1));
    }

    [TestCase(Region.Undefined, null)]
    [TestCase(Region.EuNorth1, "eu-north-1")]
    public void ShouldResolveRegion(Region region, string expectedSystemName)
    {
        var endpoint = ClientFactory.GetRegion(region);

        Assert.That(endpoint?.SystemName, Is.EqualTo(expectedSystemName));
    }

    [Test]
    public async Task ShouldStopWhenTokenDoesNotChange()
    {
        var fake = Fake(Page(2, "t1"), Page(0, "t1"));

        var result = await Run(ValidInput(), fake);

        Assert.That(result.Events, Has.Length.EqualTo(2));
        Assert.That(fake.Requests, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task ShouldUseBackwardTokenWhenNotStartingFromHead()
    {
        var fake = Fake(Page(1, "f1", "b1"), Page(1, "f2", "b1"));
        var input = ValidInput();
        input.StartFromHead = false;

        var result = await Run(input, fake);

        Assert.That(result.Events, Has.Length.EqualTo(2));
        Assert.That(fake.Requests[1].NextToken, Is.EqualTo("b1"));
        Assert.That(fake.Requests[0].StartFromHead, Is.False);
    }

    [Test]
    public async Task ShouldReturnNewestEventsFirstAcrossPagesWhenNotStartingFromHead()
    {
        var fake = Fake(
            PageWithMessages("f1", "b1", "msg3", "msg4"),
            PageWithMessages("f2", "b1", "msg1", "msg2"));
        var input = ValidInput();
        input.Limit = 4;
        input.StartFromHead = false;

        var result = await Run(input, fake);

        Assert.That(result.Events.Select(e => e.Message), Is.EqualTo(["msg4", "msg3", "msg2", "msg1"]));
    }

    [Test]
    public async Task ShouldMapEventsAndConvertTimesToUtc()
    {
        var fake = Fake(Page(1, "t1"), Page(0, "t1"));
        var input = ValidInput();
        input.StartTime = new DateTime(2025, 1, 31, 12, 0, 0, DateTimeKind.Unspecified);
        input.EndTime = new DateTime(2025, 1, 31, 14, 0, 0, DateTimeKind.Utc);

        var result = await Run(input, fake);

        Assert.That(result.Events[0].Message, Is.EqualTo("msg0"));
        Assert.That(result.Events[0].Timestamp, Is.EqualTo(new DateTime(2025, 1, 31, 12, 0, 0, DateTimeKind.Utc)));
        Assert.That(result.Events[0].IngestionTime, Is.EqualTo(new DateTime(2025, 1, 31, 12, 0, 1, DateTimeKind.Utc)));
        Assert.That(fake.Requests[0].StartTime, Is.EqualTo(new DateTime(2025, 1, 31, 12, 0, 0, DateTimeKind.Utc)));
        Assert.That(fake.Requests[0].StartTime, Is.Not.Null);
        Assert.That(fake.Requests[0].StartTime.Value.Kind, Is.EqualTo(DateTimeKind.Utc));
        Assert.That(fake.Requests[0].EndTime, Is.EqualTo(new DateTime(2025, 1, 31, 14, 0, 0, DateTimeKind.Utc)));
    }

    [Test]
    public async Task ShouldLeaveTimeRangeOpenWhenNotGiven()
    {
        var fake = Fake(Page(0, "t1"), Page(0, "t1"));

        await Run(ValidInput(), fake);

        Assert.That(fake.Requests[0].StartTime, Is.Null);
        Assert.That(fake.Requests[0].EndTime, Is.Null);
    }

    [Test]
    public async Task ShouldThrowWhenInputIsInvalidAndThrowErrorOnFailureIsTrue()
    {
        var input = ValidInput();
        input.LogStreamName = "bad:name";

        await Assert.ThrowsAsync<System.ComponentModel.DataAnnotations.ValidationException>(() => Run(input, Fake()));
    }

    [Test]
    public async Task ShouldReturnFailedResultWhenClientThrows()
    {
        var options = new Options { ThrowErrorOnFailure = false };

        var result = await AmazonCloudWatch.Execute(
            ValidInput(),
            new Connection(),
            options,
            _ => Throwing(new ResourceNotFoundException("missing")),
            CancellationToken.None);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Events, Is.Empty);
        Assert.That(result.Error.AdditionalInfo, Is.TypeOf<ResourceNotFoundException>());
    }

    [Test]
    public async Task ShouldThrowWhenCancelled()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        var token = cts.Token;

        await Assert.ThrowsAsync<OperationCanceledException>(() => AmazonCloudWatch.Execute(
            ValidInput(),
            new Connection(),
            new Options { ThrowErrorOnFailure = false },
            _ => Fake().Client,
            token));
    }

    private static Input ValidInput(int limit = 100) => new()
    {
        LogGroupName = "/group",
        LogStreamName = "stream",
        Limit = limit,
    };

    private static GetLogEventsResponse Page(int count, string forward, string backward = null) => new()
    {
        Events =
        [
            .. Enumerable.Range(0, count).Select(i => new OutputLogEvent
            {
                Message = $"msg{i}",
                Timestamp = new DateTime(2025, 1, 31, 12, 0, 0, DateTimeKind.Utc),
                IngestionTime = new DateTime(2025, 1, 31, 12, 0, 1, DateTimeKind.Utc),
            }),
        ],
        NextForwardToken = forward,
        NextBackwardToken = backward,
    };

    private static GetLogEventsResponse PageWithMessages(string forward, string backward, params string[] messages) => new()
    {
        Events =
        [
            .. messages.Select(message => new OutputLogEvent
            {
                Message = message,
                Timestamp = new DateTime(2025, 1, 31, 12, 0, 0, DateTimeKind.Utc),
                IngestionTime = new DateTime(2025, 1, 31, 12, 0, 1, DateTimeKind.Utc),
            }),
        ],
        NextForwardToken = forward,
        NextBackwardToken = backward,
    };

    private static Task<Result> Run(Input input, FakeClient fake) => AmazonCloudWatch.Execute(
        input,
        new Connection(),
        new Options(),
        _ => fake.Client,
        CancellationToken.None);

    private static FakeClient Fake(params GetLogEventsResponse[] pages) => new(pages);

    private static IAmazonCloudWatchLogs Throwing(Exception error)
    {
        var client = Substitute.For<IAmazonCloudWatchLogs>();
        client.GetLogEventsAsync(Arg.Any<GetLogEventsRequest>(), Arg.Any<CancellationToken>())
            .Returns<Task<GetLogEventsResponse>>(_ => throw error);
        return client;
    }
}
