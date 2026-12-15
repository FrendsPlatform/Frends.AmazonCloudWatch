using Amazon.CloudWatchLogs.Model;
using Frends.AmazonCloudWatch.RunLogsInsightsQuery.Definitions;
using Frends.AmazonCloudWatch.RunLogsInsightsQuery.Enums;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using ValidationException = System.ComponentModel.DataAnnotations.ValidationException;

namespace Frends.AmazonCloudWatch.RunLogsInsightsQuery.Tests;

[TestFixture]
internal class FunctionalTests : TestBase
{
    [Test]
    public async Task ShouldReturnAllSeededEvents()
    {
        var result = await AmazonCloudWatch.RunLogsInsightsQuery(
            DefaultInput(),
            DefaultConnection(),
            DefaultOptions(),
            CancellationToken.None);
        var rows = (JArray)result.Rows;

        Assert.That(result.Success, Is.True);
        Assert.That(result.QueryId, Is.Not.Empty);
        Assert.That(rows, Has.Count.EqualTo(SeededEventCount));
        Assert.That(rows[0]["@message"]?.ToString(), Is.EqualTo("Test log message 0"));
        Assert.That(((JObject)rows[0]).ContainsKey("@timestamp"), Is.True);
        Assert.That(((JObject)rows[0]).ContainsKey("@ptr"), Is.False);
        Assert.That(result.Statistics.RecordsMatched, Is.EqualTo(SeededEventCount));
        Assert.That(result.Statistics.RecordsScanned, Is.GreaterThanOrEqualTo(SeededEventCount));
        Assert.That(result.Statistics.LogGroupsScanned, Is.EqualTo(1));
        Assert.That(result.Error, Is.Null);
    }

    [Test]
    public async Task ShouldRespectLimit()
    {
        var input = DefaultInput();
        input.Limit = 2;

        var result = await AmazonCloudWatch.RunLogsInsightsQuery(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);
        var rows = (JArray)result.Rows;

        Assert.That(result.Success, Is.True);
        Assert.That(rows.Select(r => r["@message"]?.ToString()), Is.EqualTo(new[] { "Test log message 0", "Test log message 1" }));
    }

    [Test]
    public async Task ShouldReturnAggregatedRowsFromStatsQuery()
    {
        var input = DefaultInput();
        input.QueryString = $"{StreamFilter} | stats count(*) as total";

        var result = await AmazonCloudWatch.RunLogsInsightsQuery(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);
        var rows = (JArray)result.Rows;

        Assert.That(result.Success, Is.True);
        Assert.That(rows, Has.Count.EqualTo(1));
        Assert.That(rows[0]["total"]?.ToString(), Is.EqualTo(SeededEventCount.ToString()));
    }

    [Test]
    public async Task ShouldReturnEmptyRowsWhenNothingMatches()
    {
        var input = DefaultInput();
        input.QueryString = $"fields @message | {StreamFilter} | filter @message like /no-such-message/";

        var result = await AmazonCloudWatch.RunLogsInsightsQuery(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That((JArray)result.Rows, Is.Empty);
        Assert.That(result.Statistics.RecordsMatched, Is.Zero);
    }

    [Test]
    public async Task ShouldReturnFailedResultWhenQueryIsMalformed()
    {
        var input = DefaultInput();
        input.QueryString = "fields @timestamp | filter (";
        var options = DefaultOptions();
        options.ThrowErrorOnFailure = false;

        var result = await AmazonCloudWatch.RunLogsInsightsQuery(input, DefaultConnection(), options, CancellationToken.None);

        Assert.That(result.Success, Is.False);
        Assert.That(result.QueryId, Is.Null);
        Assert.That((JArray)result.Rows, Is.Empty);
        Assert.That(result.Error.AdditionalInfo, Is.TypeOf<MalformedQueryException>());
    }

    [Test]
    public async Task ShouldRunQueryWithDefaultCredentialChain()
    {
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.DefaultCredentialChain,
            Region = Region.EuNorth1,
        };

        var result = await AmazonCloudWatch.RunLogsInsightsQuery(DefaultInput(), connection, DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That((JArray)result.Rows, Has.Count.EqualTo(SeededEventCount));
    }

    [Test]
    public async Task ShouldRunQueryWithAwsProfile()
    {
        using var profile = CreateTemporaryAwsProfile();
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuNorth1,
            ProfileName = profile.ProfileName,
            ProfilesLocation = profile.ProfilesLocation,
        };

        var result = await AmazonCloudWatch.RunLogsInsightsQuery(DefaultInput(), connection, DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That((JArray)result.Rows, Has.Count.EqualTo(SeededEventCount));
    }

    [Test]
    public async Task ShouldFailWhenAwsProfileDoesNotExist()
    {
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuNorth1,
            ProfileName = "profile-that-does-not-exist",
        };
        var options = DefaultOptions();
        options.ThrowErrorOnFailure = false;

        var result = await AmazonCloudWatch.RunLogsInsightsQuery(DefaultInput(), connection, options, CancellationToken.None);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.Message, Does.Contain("profile-that-does-not-exist"));
    }
}
