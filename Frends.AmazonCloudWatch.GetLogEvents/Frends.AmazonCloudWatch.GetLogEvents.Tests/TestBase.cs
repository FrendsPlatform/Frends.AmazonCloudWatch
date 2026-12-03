using Amazon;
using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using Amazon.Runtime;
using dotenv.net;
using Frends.AmazonCloudWatch.GetLogEvents.Definitions;
using Frends.AmazonCloudWatch.GetLogEvents.Enums;
using Frends.AmazonCloudWatch.GetLogEvents.Tests.Helpers;
using NUnit.Framework;

namespace Frends.AmazonCloudWatch.GetLogEvents.Tests;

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

    private static string LogGroupName => "/frends/tests/cloudwatch-logs";

    private static string LogStreamName { get; } =
        $"test-get-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}";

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
                LogEvents =
                [
                    .. Enumerable.Range(0, SeededEventCount)
                        .Select(i => new InputLogEvent
                        {
                            Message = $"Test log message {i}",
                            Timestamp = FirstEventTime.AddMinutes(i),
                        }),
                ],
            });

        // Events become readable shortly after they are accepted.
        for (var attempt = 0; attempt < 20; attempt++)
        {
            var response = await client.GetLogEventsAsync(
                new GetLogEventsRequest
                {
                    LogGroupName = LogGroupName,
                    LogStreamName = LogStreamName,
                    StartFromHead = true,
                });

            if (response.Events.Count >= SeededEventCount) return;
            await Task.Delay(500);
        }
    }

    protected static Options DefaultOptions() => new();

    protected static Input DefaultInput() => new()
    {
        LogGroupName = LogGroupName,
        LogStreamName = LogStreamName,
    };

    protected Connection DefaultConnection() => new()
    {
        AuthenticationType = AuthenticationType.AccessKey,
        Region = Regions.EuNorth1,
        AccessKeyId = AccessKey,
        SecretAccessKey = SecretKey,
    };

    protected TemporaryAwsProfile CreateTemporaryAwsProfile() =>
        new(AccessKey, SecretKey);

    private static string GetEnvVar(string name) => Environment.GetEnvironmentVariable(name) ??
                                                    throw new System.InvalidOperationException(
                                                        $"Missing required env var: {name}");
}
