using Amazon;
using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using Amazon.Runtime;
using dotenv.net;
using Frends.AmazonCloudWatch.PutLogEvents.Definitions;
using Frends.AmazonCloudWatch.PutLogEvents.Enums;
using Frends.AmazonCloudWatch.PutLogEvents.Tests.Helpers;
using NUnit.Framework;

namespace Frends.AmazonCloudWatch.PutLogEvents.Tests;

internal abstract class TestBase
{
    internal TestBase()
    {
        DotEnv.Load();
        AccessKey = GetEnvVar("AWS_ACCESS_KEY_ID");
        SecretKey = GetEnvVar("AWS_SECRET_ACCESS_KEY");
    }

    protected static string LogGroupName { get; } = "/frends/tests/cloudwatch-logs";

    protected string LogStreamName { get; } =
        $"test-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}";

    protected string AccessKey { get; }

    protected string SecretKey { get; }

    [OneTimeSetUp]
    public async Task EnsureLogGroupAndStream()
    {
        using var client = CreateLogsClient();

        try
        {
            await client.CreateLogGroupAsync(new CreateLogGroupRequest { LogGroupName = LogGroupName });
        }
        catch (ResourceAlreadyExistsException)
        {
        }

        await client.CreateLogStreamAsync(new CreateLogStreamRequest
        {
            LogGroupName = LogGroupName,
            LogStreamName = LogStreamName,
        });
    }

    [OneTimeTearDown]
    public async Task DeleteLogStream()
    {
        using var client = CreateLogsClient();

        try
        {
            // Deletes the stream together with its events. The shared log group is left in place.
            await client.DeleteLogStreamAsync(new DeleteLogStreamRequest
            {
                LogGroupName = LogGroupName,
                LogStreamName = LogStreamName,
            });
        }
        catch (ResourceNotFoundException)
        {
            // Setup failed before the stream was created, or it was already deleted.
        }
    }

    protected static string GetEnvVar(string name) => Environment.GetEnvironmentVariable(name) ??
                                                throw new System.InvalidOperationException(
                                                    $"Missing required env var: {name}");

    protected static Options DefaultOptions() => new();

    protected Input DefaultInput() => new()
    {
        LogGroupName = LogGroupName,
        LogStreamName = LogStreamName,
        LogEvents =
        [
            new LogEntry { Message = "Test log message", Timestamp = DateTime.UtcNow },
        ],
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

    private AmazonCloudWatchLogsClient CreateLogsClient() =>
    new(new BasicAWSCredentials(AccessKey, SecretKey), RegionEndpoint.EUNorth1);
}
