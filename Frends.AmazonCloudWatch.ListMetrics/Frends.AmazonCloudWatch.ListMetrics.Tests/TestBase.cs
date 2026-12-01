using dotenv.net;
using Frends.AmazonCloudWatch.ListMetrics.Definitions;
using Frends.AmazonCloudWatch.ListMetrics.Enums;
using Frends.AmazonCloudWatch.ListMetrics.Helpers;
using Frends.AmazonCloudWatch.ListMetrics.Tests.Helpers;
using NUnit.Framework;
using Sdk = Amazon.CloudWatch.Model;

namespace Frends.AmazonCloudWatch.ListMetrics.Tests;

internal abstract class TestBase
{
    protected const string TestNamespace = "Frends/ListMetricsTests";
    protected const string MetricA = "MetricA";
    protected const string MetricB = "MetricB";
    protected const string EnvironmentName = "Environment";
    protected const string EnvironmentValue = "Test";
    protected const string ServiceName = "Service";
    protected const string ServiceValue = "Orders";

    internal TestBase()
    {
        DotEnv.Load();
        AccessKey = GetEnvVar("AWS_ACCESS_KEY_ID");
        SecretKey = GetEnvVar("AWS_SECRET_ACCESS_KEY");
    }

    public string AccessKey { get; }

    public string SecretKey { get; }

    // Publishes two metrics and waits until CloudWatch lists them, which can take a few minutes after the first publish.
    [OneTimeSetUp]
    public async Task SeedMetrics()
    {
        using var client = ClientFactory.Create(DefaultConnection());
        await client.PutMetricDataAsync(new Sdk.PutMetricDataRequest
        {
            Namespace = TestNamespace,
            MetricData =
            [
                new Sdk.MetricDatum
                {
                    MetricName = MetricA,
                    Value = 1,
                    Dimensions = [new Sdk.Dimension { Name = EnvironmentName, Value = EnvironmentValue }],
                },
                new Sdk.MetricDatum
                {
                    MetricName = MetricB,
                    Value = 2,
                    Dimensions =
                    [
                        new Sdk.Dimension { Name = EnvironmentName, Value = EnvironmentValue },
                        new Sdk.Dimension { Name = ServiceName, Value = ServiceValue },
                    ],
                },
            ],
        });

        var deadline = DateTime.UtcNow.AddMinutes(10);
        while (DateTime.UtcNow < deadline)
        {
            var result = await AmazonCloudWatch.ListMetrics(
                DefaultInput(),
                DefaultConnection(),
                DefaultOptions(),
                CancellationToken.None);

            if (result.Metrics.Select(m => m.MetricName).Distinct().Count() >= 2) return;

            await Task.Delay(TimeSpan.FromSeconds(15));
        }

        Assert.Fail("Seeded metrics did not become listable within 10 minutes.");
    }

    protected static Input DefaultInput() => new() { Namespace = TestNamespace };

    protected static Options DefaultOptions() => new();

    protected static string GetEnvVar(string name) => Environment.GetEnvironmentVariable(name) ??
                                                    throw new InvalidOperationException(
                                                        $"Missing required env var: {name}");

    protected Connection DefaultConnection() => new()
    {
        AuthenticationType = AuthenticationType.AccessKey,
        Region = Region.EuNorth1,
        AccessKey = AccessKey,
        SecretKeySecret = SecretKey,
    };

    protected TemporaryAwsProfile CreateTemporaryAwsProfile() => new(AccessKey, SecretKey);
}
