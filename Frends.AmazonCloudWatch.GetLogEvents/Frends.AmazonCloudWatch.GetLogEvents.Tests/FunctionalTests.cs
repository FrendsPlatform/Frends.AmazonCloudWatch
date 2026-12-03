using System.ComponentModel.DataAnnotations;
using Frends.AmazonCloudWatch.GetLogEvents.Definitions;
using Frends.AmazonCloudWatch.GetLogEvents.Enums;
using NUnit.Framework;

namespace Frends.AmazonCloudWatch.GetLogEvents.Tests;

[TestFixture]
internal class FunctionalTests : TestBase
{
    [Test]
    public async Task ShouldGetAllLogEvents()
    {
        var result = await AmazonCloudWatch.GetLogEvents(
            DefaultInput(),
            DefaultConnection(),
            DefaultOptions(),
            CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Events, Has.Length.EqualTo(SeededEventCount));
        Assert.That(result.Events[0].Message, Is.EqualTo("Test log message 0"));
        Assert.That(result.Events[0].Timestamp, Is.EqualTo(FirstEventTime).Within(TimeSpan.FromSeconds(1)));
        Assert.That(result.Error, Is.Null);
    }

    [Test]
    public async Task ShouldRespectLimit()
    {
        var input = DefaultInput();
        input.Limit = 2;

        var result = await AmazonCloudWatch.GetLogEvents(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Events.Select(e => e.Message), Is.EqualTo(["Test log message 0", "Test log message 1"]));
    }

    [Test]
    public async Task ShouldReturnNewestEventsFirstWhenNotStartingFromHead()
    {
        var input = DefaultInput();
        input.StartFromHead = false;
        input.Limit = 2;

        var result = await AmazonCloudWatch.GetLogEvents(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Events.Select(e => e.Message), Is.EquivalentTo(["Test log message 3", "Test log message 4"]));
    }

    [Test]
    public async Task ShouldFilterByTimeRange()
    {
        var input = DefaultInput();
        input.StartTime = FirstEventTime.AddMinutes(1).AddSeconds(-1);
        input.EndTime = FirstEventTime.AddMinutes(3);

        var result = await AmazonCloudWatch.GetLogEvents(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Events.Select(e => e.Message), Is.EqualTo(["Test log message 1", "Test log message 2"]));
    }

    [Test]
    public async Task ShouldReturnEmptyListWhenNoEventsMatch()
    {
        var input = DefaultInput();
        input.StartTime = DateTime.UtcNow.AddDays(1);

        var result = await AmazonCloudWatch.GetLogEvents(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Events, Is.Empty);
    }

    [Test]
    public async Task ShouldFailValidationWhenLimitIsOutOfRange()
    {
        var input = DefaultInput();
        input.Limit = 0;
        var options = DefaultOptions();
        options.ThrowErrorOnFailure = false;

        var result = await AmazonCloudWatch.GetLogEvents(input, DefaultConnection(), options, CancellationToken.None);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.AdditionalInfo, Is.TypeOf<ValidationException>());
        Assert.That(result.Error.Message, Does.Contain("Limit"));
    }

    [Test]
    public void ShouldThrowWhenLogStreamDoesNotExistAndThrowErrorOnFailureIsTrue()
    {
        var input = DefaultInput();
        input.LogStreamName = "stream-that-does-not-exist";

        Assert.ThrowsAsync<Amazon.CloudWatchLogs.Model.ResourceNotFoundException>(() =>
            AmazonCloudWatch.GetLogEvents(input, DefaultConnection(), DefaultOptions(), CancellationToken.None));
    }

    [Test]
    public async Task ShouldReturnFailedResultWhenLogStreamDoesNotExist()
    {
        var input = DefaultInput();
        input.LogStreamName = "stream-that-does-not-exist";
        var options = DefaultOptions();
        options.ThrowErrorOnFailure = false;

        var result = await AmazonCloudWatch.GetLogEvents(input, DefaultConnection(), options, CancellationToken.None);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Events, Is.Empty);
        Assert.That(result.Error.Message, Is.Not.Empty);
        Assert.That(result.Error.AdditionalInfo, Is.Not.Null);
    }

    [Test]
    public async Task ShouldUseCustomErrorMessageOnFailure()
    {
        var input = DefaultInput();
        input.LogStreamName = "stream-that-does-not-exist";
        var options = DefaultOptions();
        options.ThrowErrorOnFailure = false;
        options.ErrorMessageOnFailure = "Custom error";

        var result = await AmazonCloudWatch.GetLogEvents(input, DefaultConnection(), options, CancellationToken.None);

        Assert.That(result.Error.Message, Does.StartWith("Custom error: "));
    }

    [Test]
    public async Task ShouldReturnFailedResultWithInvalidCredentials()
    {
        var connection = DefaultConnection();
        connection.AccessKeyId = "AKIAINVALIDKEY000000";
        connection.SecretAccessKey = "invalidsecretkeyinvalidsecretkeyinvalid00";
        var options = DefaultOptions();
        options.ThrowErrorOnFailure = false;

        var result = await AmazonCloudWatch.GetLogEvents(DefaultInput(), connection, options, CancellationToken.None);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.Message, Is.Not.Empty);
    }

    [Test]
    public async Task ShouldGetLogEventsWithDefaultCredentialChain()
    {
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.DefaultCredentialChain,
            Region = Regions.EuNorth1,
        };

        var result = await AmazonCloudWatch.GetLogEvents(DefaultInput(), connection, DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Events, Has.Length.EqualTo(SeededEventCount));
    }

    [Test]
    public async Task ShouldGetLogEventsWithAwsProfile()
    {
        using var profile = CreateTemporaryAwsProfile();
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Regions.EuNorth1,
            ProfileName = profile.ProfileName,
            ProfilesLocation = profile.ProfilesLocation,
        };

        var result = await AmazonCloudWatch.GetLogEvents(DefaultInput(), connection, DefaultOptions(), CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Events, Has.Length.EqualTo(SeededEventCount));
    }

    [Test]
    public async Task ShouldFailWhenAwsProfileDoesNotExist()
    {
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Regions.EuNorth1,
            ProfileName = "profile-that-does-not-exist",
        };
        var options = DefaultOptions();
        options.ThrowErrorOnFailure = false;

        var result = await AmazonCloudWatch.GetLogEvents(DefaultInput(), connection, options, CancellationToken.None);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.Message, Does.Contain("profile-that-does-not-exist"));
    }
}
