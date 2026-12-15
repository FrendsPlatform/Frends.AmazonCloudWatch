using Amazon;
using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using Amazon.Runtime;
using dotenv.net;
using Frends.AmazonCloudWatch.RunLogsInsightsQuery.Definitions;
using Frends.AmazonCloudWatch.RunLogsInsightsQuery.Enums;
using Frends.AmazonCloudWatch.RunLogsInsightsQuery.Tests.Helpers;
using NUnit.Framework;
using InvalidOperationException = System.InvalidOperationException;

namespace Frends.AmazonCloudWatch.RunLogsInsightsQuery.Tests;

internal abstract class TestBase
{
    protected const int SeededEventCount = 5;

    internal TestBase()
    {
        DotEnv.Load();
        AccessKey = GetEnvVar("AWS_ACCESS_KEY_ID");
        SecretKey = GetEnvVar("AWS_SECRET_ACCESS_KEY");
    }

    protected static DateTime FirstEventTime { get; } = DateTime.UtcNow.AddMinutes(-30);

    protected static string LogGroupName => "/frends/tests/cloudwatch-logs";

    protected static string LogStreamName { get; } =
        $"test-insights-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}";

    // Limits every query to the events seeded by this test run, the log group is shared with other tests.
    protected static string StreamFilter => $"filter @logStream = '{LogStreamName}'";

    private string AccessKey { get; }

    private string SecretKey { get; }

    [OneTimeSetUp]
    public async Task SeedLogStream()
    {
        using var client = new AmazonCloudWatchLogsClient(
            new BasicAWSCredentials(AccessKey, SecretKey),
            RegionEndpoint.EUNorth1);

        try
        {
            await client.CreateLogGroupAsync(new CreateLogGroupRequest { LogGroupName = LogGroupName });
        }
        catch (ResourceAlreadyExistsException)
        {
        }

        await client.CreateLogStreamAsync(
            new CreateLogStreamRequest
            {
                LogGroupName = LogGroupName,
                LogStreamName = LogStreamName,
            });

        await client.PutLogEventsAsync(
            new PutLogEventsRequest
            {
                LogGroupName = LogGroupName,
                LogStreamName = LogStreamName,
                LogEvents = Enumerable.Range(0, SeededEventCount)
                    .Select(i => new InputLogEvent
                    {
                        Message = $"Test log message {i}",
                        Timestamp = FirstEventTime.AddMinutes(i),
                    })
                    .ToList(),
            });

        await WaitUntilEventsAreQueryable(client);
    }

    [OneTimeTearDown]
    public async Task DeleteLogStream()
    {
        using var client = new AmazonCloudWatchLogsClient(
            new BasicAWSCredentials(AccessKey, SecretKey),
            RegionEndpoint.EUNorth1);

        try
        {
            await client.DeleteLogStreamAsync(
                new DeleteLogStreamRequest
                {
                    LogGroupName = LogGroupName,
                    LogStreamName = LogStreamName,
                });
        }
        catch (ResourceNotFoundException)
        {
            // Stream was never created (setup failed earlier) or is already gone.
        }
    }

    protected static Options DefaultOptions() => new()
    {
        TimeoutSeconds = 120,
        PollingIntervalMilliseconds = 500,
    };

    protected static Input DefaultInput() => new()
    {
        QueryString = $"fields @timestamp, @message | {StreamFilter} | sort @timestamp asc",
        LogGroupNames = [LogGroupName],
        StartTime = FirstEventTime.AddMinutes(-1),
        EndTime = DateTime.UtcNow.AddMinutes(1),
    };

    protected Connection DefaultConnection() => new()
    {
        AuthenticationType = AuthenticationType.AccessKey,
        Region = Region.EuNorth1,
        AccessKeyId = AccessKey,
        SecretAccessKey = SecretKey,
    };

    protected TemporaryAwsProfile CreateTemporaryAwsProfile() =>
        new(AccessKey, SecretKey);

    // Events are indexed for Logs Insights some time after they are accepted, usually within a minute.
    private static async Task WaitUntilEventsAreQueryable(IAmazonCloudWatchLogs client)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        var token = deadline.Token;
        string activeQueryId = null;

        try
        {
            while (true)
            {
                var start = await client.StartQueryAsync(
                    new StartQueryRequest
                    {
                        LogGroupIdentifiers = [LogGroupName],
                        QueryString = $"{StreamFilter} | stats count(*) as total",
                        StartTime = new DateTimeOffset(FirstEventTime.AddMinutes(-1)).ToUnixTimeSeconds(),
                        EndTime = new DateTimeOffset(DateTime.UtcNow.AddMinutes(1)).ToUnixTimeSeconds(),
                    },
                    token);

                activeQueryId = start.QueryId;

                GetQueryResultsResponse response;
                do
                {
                    await Task.Delay(1000, token);
                    response = await client.GetQueryResultsAsync(
                        new GetQueryResultsRequest { QueryId = activeQueryId },
                        token);
                }
                while (response.Status == QueryStatus.Running || response.Status == QueryStatus.Scheduled);

                activeQueryId = null; // query finished, nothing to stop

                var total = response.Results?.FirstOrDefault()?.FirstOrDefault(f => f.Field == "total")?.Value;
                if (total == SeededEventCount.ToString()) return;

                await Task.Delay(5000, token);
            }
        }
        catch (OperationCanceledException) when (deadline.IsCancellationRequested)
        {
            if (activeQueryId is not null)
            {
                try
                {
                    // Deliberately not using the cancelled token.
                    await client.StopQueryAsync(new StopQueryRequest { QueryId = activeQueryId });
                }
                catch (Exception)
                {
                    // Best effort: the query may have just finished.
                }
            }

            throw new InvalidOperationException(
                "Seeded log events did not become queryable by Logs Insights in time.");
        }
    }

    private static string GetEnvVar(string name) => Environment.GetEnvironmentVariable(name) ??
                                                    throw new InvalidOperationException(
                                                        $"Missing required env var: {name}");
}
