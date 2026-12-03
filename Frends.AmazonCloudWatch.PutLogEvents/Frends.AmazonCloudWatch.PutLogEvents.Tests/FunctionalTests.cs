using System.ComponentModel.DataAnnotations;
using Frends.AmazonCloudWatch.PutLogEvents.Definitions;
using Frends.AmazonCloudWatch.PutLogEvents.Enums;
using NUnit.Framework;

namespace Frends.AmazonCloudWatch.PutLogEvents.Tests;

[TestFixture]
internal class FunctionalTests : TestBase
{
    [Test]
    public async Task ShouldPutSingleLogEvent()
    {
        var result = await AmazonCloudWatch.PutLogEvents(
            DefaultInput(),
            DefaultConnection(),
            DefaultOptions(),
            CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.EventsSent, Is.EqualTo(1));
        Assert.That(result.RejectedEvents, Is.Empty);
        Assert.That(result.Error, Is.Null);
    }

    //[Test]
    //public async Task ShouldPutMultipleEventsInChronologicalOrder()
    //{
    //    var input = DefaultInput();
    //    input.LogEvents =
    //    [
    //        new LogEntry { Message = "First", Timestamp = DateTime.UtcNow.AddMinutes(-10) },
    //        new LogEntry { Message = "Local time", Timestamp = DateTime.Now.AddMinutes(-5) },
    //        new LogEntry { Message = "Last", Timestamp = DateTime.UtcNow.AddMinutes(-1) },
    //    ];

    //    var result = await AmazonCloudWatch.PutLogEvents(
    //        input,
    //        DefaultConnection(),
    //        DefaultOptions(),
    //        CancellationToken.None);

    //    Assert.That(result.Success, Is.True);
    //    Assert.That(result.EventsSent, Is.EqualTo(3));
    //    Assert.That(result.RejectedEvents, Is.Empty);
    //    Assert.That(result.Error, Is.Null);
    //}

    //[Test]
    //public async Task ShouldReturnAwsErrorWhenEventsAreNotInChronologicalOrder()
    //{
    //    var input = DefaultInput();
    //    input.LogEvents =
    //    [
    //        new LogEntry { Message = "Newer", Timestamp = DateTime.UtcNow.AddMinutes(-1) },
    //        new LogEntry { Message = "Older", Timestamp = DateTime.UtcNow.AddMinutes(-10) },
    //    ];
    //    var options = DefaultOptions();
    //    options.ThrowErrorOnFailure = false;

    //    var result = await AmazonCloudWatch.PutLogEvents(input, DefaultConnection(), options, CancellationToken.None);

    //    Assert.That(result.Success, Is.False);
    //    Assert.That(result.EventsSent, Is.EqualTo(0));
    //    Assert.That(result.Error.AdditionalInfo, Is.TypeOf<Amazon.CloudWatchLogs.Model.InvalidParameterException>());
    //}

    //[Test]
    //public async Task ShouldFailValidationWhenTimestampIsMissing()
    //{
    //    var input = DefaultInput();
    //    input.LogEvents[0].Timestamp = null;
    //    var options = DefaultOptions();
    //    options.ThrowErrorOnFailure = false;

    //    var result = await AmazonCloudWatch.PutLogEvents(input, DefaultConnection(), options, CancellationToken.None);

    //    Assert.That(result.Success, Is.False);
    //    Assert.That(result.Error.AdditionalInfo, Is.TypeOf<ValidationException>());
    //    Assert.That(result.Error.Message, Does.Contain("LogEvents[0]").And.Contain("Timestamp"));
    //}

    //[Test]
    //public async Task ShouldReturnFailedResultWhenLogStreamDoesNotExist()
    //{
    //    var input = DefaultInput();
    //    input.LogStreamName = "stream-that-does-not-exist";
    //    var options = DefaultOptions();
    //    options.ThrowErrorOnFailure = false;

    //    var result = await AmazonCloudWatch.PutLogEvents(input, DefaultConnection(), options, CancellationToken.None);

    //    Assert.That(result.Success, Is.False);
    //    Assert.That(result.EventsSent, Is.EqualTo(0));
    //    Assert.That(result.Error, Is.Not.Null);
    //    Assert.That(result.Error.Message, Is.Not.Empty);
    //    Assert.That(result.Error.AdditionalInfo, Is.Not.Null);
    //}

    //[Test]
    //public async Task ShouldReturnFailedResultWithInvalidCredentials()
    //{
    //    var connection = DefaultConnection();
    //    connection.AccessKeyId = "AKIAINVALIDKEY000000";
    //    connection.SecretAccessKey = "invalidsecretkeyinvalidsecretkeyinvalid00";
    //    var options = DefaultOptions();
    //    options.ThrowErrorOnFailure = false;

    //    var result = await AmazonCloudWatch.PutLogEvents(DefaultInput(), connection, options, CancellationToken.None);

    //    Assert.That(result.Success, Is.False);
    //    Assert.That(result.EventsSent, Is.EqualTo(0));
    //    Assert.That(result.Error.Message, Is.Not.Empty);
    //}

    //[Test]
    //public async Task ShouldPutLogEventWithDefaultCredentialChain()
    //{
    //    var connection = new Connection
    //    {
    //        AuthenticationType = AuthenticationType.DefaultCredentialChain,
    //        Region = Regions.EuNorth1,
    //    };

    //    var result = await AmazonCloudWatch.PutLogEvents(DefaultInput(), connection, DefaultOptions(), CancellationToken.None);

    //    Assert.That(result.Success, Is.True);
    //    Assert.That(result.EventsSent, Is.EqualTo(1));
    //}

    //[Test]
    //public async Task ShouldPutLogEventWithAwsProfile()
    //{
    //    using var profile = CreateTemporaryAwsProfile();
    //    var connection = new Connection
    //    {
    //        AuthenticationType = AuthenticationType.AwsProfile,
    //        Region = Regions.EuNorth1,
    //        ProfileName = profile.ProfileName,
    //        ProfilesLocation = profile.ProfilesLocation,
    //    };

    //    var result = await AmazonCloudWatch.PutLogEvents(DefaultInput(), connection, DefaultOptions(), CancellationToken.None);

    //    Assert.That(result.Success, Is.True);
    //    Assert.That(result.EventsSent, Is.EqualTo(1));
    //    Assert.That(result.Error, Is.Null);
    //}

    //[Test]
    //public async Task ShouldFailWhenAwsProfileDoesNotExist()
    //{
    //    var connection = new Connection
    //    {
    //        AuthenticationType = AuthenticationType.AwsProfile,
    //        Region = Regions.EuNorth1,
    //        ProfileName = "profile-that-does-not-exist",
    //    };
    //    var options = DefaultOptions();
    //    options.ThrowErrorOnFailure = false;

    //    var result = await AmazonCloudWatch.PutLogEvents(DefaultInput(), connection, options, CancellationToken.None);

    //    Assert.That(result.Success, Is.False);
    //    Assert.That(result.Error.Message, Does.Contain("profile-that-does-not-exist"));
    //}

    //[Test]
    //public async Task ShouldReturnRejectedEventWhenTimestampIsOlderThan14Days()
    //{
    //    var input = DefaultInput();
    //    input.LogEvents =
    //    [
    //        new LogEntry { Message = "Too old", Timestamp = DateTime.UtcNow.AddDays(-15) },
    //        new LogEntry { Message = "Valid", Timestamp = DateTime.UtcNow },
    //    ];
    //    var options = DefaultOptions();
    //    options.ThrowErrorOnFailure = false;

    //    var result = await AmazonCloudWatch.PutLogEvents(input, DefaultConnection(), options, CancellationToken.None);

    //    Assert.That(result.Success, Is.False);
    //    Assert.That(result.EventsSent, Is.EqualTo(1));
    //    Assert.That(result.RejectedEvents, Has.Length.EqualTo(1));
    //    Assert.That(result.RejectedEvents[0].Index, Is.EqualTo(0));
    //    Assert.That(result.RejectedEvents[0].Message, Is.EqualTo("Too old"));
    //    Assert.That(result.RejectedEvents[0].Reason, Is.AnyOf(RejectionReason.TooOld, RejectionReason.Expired));
    //    Assert.That(result.Error.Message, Does.Contain("0 ("));
    //}

    //[Test]
    //public async Task ShouldReturnAwsErrorWhenEventsSpanMoreThan24Hours()
    //{
    //    var input = DefaultInput();
    //    input.LogEvents =
    //    [
    //        new LogEntry { Message = "A", Timestamp = DateTime.UtcNow.AddHours(-30) },
    //        new LogEntry { Message = "B", Timestamp = DateTime.UtcNow },
    //    ];
    //    var options = DefaultOptions();
    //    options.ThrowErrorOnFailure = false;

    //    var result = await AmazonCloudWatch.PutLogEvents(input, DefaultConnection(), options, CancellationToken.None);

    //    Assert.That(result.Success, Is.False);
    //    Assert.That(result.EventsSent, Is.EqualTo(0));
    //    Assert.That(result.Error.AdditionalInfo, Is.TypeOf<Amazon.CloudWatchLogs.Model.InvalidParameterException>());
    //}
}
