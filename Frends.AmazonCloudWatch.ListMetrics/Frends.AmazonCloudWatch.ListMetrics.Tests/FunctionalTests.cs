using Frends.AmazonCloudWatch.ListMetrics.Definitions;
using Frends.AmazonCloudWatch.ListMetrics.Enums;
using NUnit.Framework;

namespace Frends.AmazonCloudWatch.ListMetrics.Tests;

[TestFixture]
internal class FunctionalTests : TestBase
{
    [Test]
    public async Task ShouldListMetricsByNamespace()
    {
        var result = await AmazonCloudWatch.ListMetrics(
            DefaultInput(),
            DefaultConnection(),
            DefaultOptions(),
            CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Error, Is.Null);
        Assert.That(result.Metrics.Select(m => m.MetricName), Is.EquivalentTo(new[] { MetricA, MetricB }));
        Assert.That(result.Metrics.All(m => m.Namespace == TestNamespace), Is.True);
        Assert.That(result.Metrics.All(m => m.OwningAccount == null), Is.True);
        Assert.That(result.NextToken, Is.Null);

        var metricB = result.Metrics.Single(m => m.MetricName == MetricB);
        Assert.That(
            metricB.Dimensions.Select(d => (d.Name, d.Value)),
            Is.EquivalentTo(new[] { (EnvironmentName, EnvironmentValue), (ServiceName, ServiceValue) }));
    }

    [Test]
    public async Task ShouldListMetricsByNamespaceAndMetricName()
    {
        var input = DefaultInput();
        input.MetricName = MetricA;

        var result = await AmazonCloudWatch.ListMetrics(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Metrics, Has.Count.EqualTo(1));
        Assert.That(result.Metrics[0].MetricName, Is.EqualTo(MetricA));
    }

    [Test]
    public async Task ShouldFilterByDimensionNameAndValue()
    {
        var input = DefaultInput();
        input.Dimensions = [new DimensionFilter { Name = ServiceName, Value = ServiceValue }];

        var result = await AmazonCloudWatch.ListMetrics(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Metrics.Select(m => m.MetricName), Is.EquivalentTo(new[] { MetricB }));
    }

    [Test]
    public async Task ShouldMatchAnyValueWhenDimensionValueIsEmpty()
    {
        var input = DefaultInput();
        input.Dimensions = [new DimensionFilter { Name = EnvironmentName }];

        var result = await AmazonCloudWatch.ListMetrics(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Metrics.Select(m => m.MetricName), Is.EquivalentTo(new[] { MetricA, MetricB }));
    }

    [Test]
    public async Task ShouldReturnEmptyListWhenNothingMatches()
    {
        var input = DefaultInput();
        input.MetricName = "MetricThatDoesNotExist";

        var result = await AmazonCloudWatch.ListMetrics(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Metrics, Is.Empty);
        Assert.That(result.NextToken, Is.Null);
    }

    [Test]
    public async Task ShouldListRecentlyActiveMetrics()
    {
        var input = DefaultInput();
        input.RecentlyActive = true;

        var result = await AmazonCloudWatch.ListMetrics(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Metrics.Select(m => m.MetricName), Is.EquivalentTo(new[] { MetricA, MetricB }));
    }

    [Test]
    public async Task ShouldReturnFailedResultWhenNextTokenIsInvalid()
    {
        var input = DefaultInput();
        input.NextToken = "not-a-valid-token";
        var options = DefaultOptions();
        options.ThrowErrorOnFailure = false;

        var result = await AmazonCloudWatch.ListMetrics(input, DefaultConnection(), options, CancellationToken.None);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Metrics, Is.Empty);
        Assert.That(result.Error.Message, Is.Not.Empty);
        Assert.That(result.Error.AdditionalInfo, Is.Not.Null);
    }

    [Test]
    public async Task ShouldListMetricsWithDefaultCredentialChain()
    {
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.DefaultCredentialChain,
            Region = Region.EuNorth1,
        };

        var result = await AmazonCloudWatch.ListMetrics(DefaultInput(), connection, DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Metrics, Is.Not.Empty);
    }

    [Test]
    public async Task ShouldListMetricsWithAwsProfile()
    {
        using var profile = CreateTemporaryAwsProfile();

        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuNorth1,
            ProfileName = profile.ProfileName,
            ProfilesLocation = profile.ProfilesLocation,
        };

        var result = await AmazonCloudWatch.ListMetrics(DefaultInput(), connection, DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Metrics.Select(m => m.MetricName), Is.EquivalentTo(new[] { MetricA, MetricB }));
    }
}
