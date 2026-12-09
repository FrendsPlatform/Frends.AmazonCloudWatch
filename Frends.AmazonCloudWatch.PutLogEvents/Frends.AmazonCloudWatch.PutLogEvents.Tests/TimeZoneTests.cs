using System.ComponentModel.DataAnnotations;
using Frends.AmazonCloudWatch.PutLogEvents.Definitions;
using Frends.AmazonCloudWatch.PutLogEvents.Helpers;
using NUnit.Framework;

namespace Frends.AmazonCloudWatch.PutLogEvents.Tests;

[TestFixture]
internal class TimeZoneTests
{
    private const string Warsaw = "Europe/Warsaw";

    [Test]
    public void UnspecifiedTimestampWithoutTimeZoneIsTreatedAsUtc()
    {
        var request = RequestBuilder.Build(CreateInput(null, Unspecified(2025, 1, 31, 12, 0)));

        Assert.That(request.LogEvents[0].Timestamp, Is.EqualTo(new DateTime(2025, 1, 31, 12, 0, 0, DateTimeKind.Utc)));
    }

    [Test]
    public void UnspecifiedTimestampIsInterpretedInGivenTimeZone()
    {
        var request = RequestBuilder.Build(CreateInput(Warsaw, Unspecified(2025, 1, 31, 12, 0), Unspecified(2025, 7, 1, 12, 0)));

        Assert.That(request.LogEvents[0].Timestamp, Is.EqualTo(new DateTime(2025, 1, 31, 11, 0, 0, DateTimeKind.Utc)));
        Assert.That(request.LogEvents[1].Timestamp, Is.EqualTo(new DateTime(2025, 7, 1, 10, 0, 0, DateTimeKind.Utc)));
    }

    [Test]
    public void UtcAndLocalTimestampsAreNotAffectedByTimeZone()
    {
        var utc = new DateTime(2025, 1, 31, 12, 0, 0, DateTimeKind.Utc);
        var local = new DateTime(2025, 1, 31, 12, 0, 0, DateTimeKind.Local);

        var request = RequestBuilder.Build(CreateInput(Warsaw, utc, local));

        Assert.That(request.LogEvents[0].Timestamp, Is.EqualTo(utc));
        Assert.That(request.LogEvents.Select(e => e.Timestamp.Value.Kind), Is.All.EqualTo(DateTimeKind.Utc));
        Assert.That(request.LogEvents[1].Timestamp, Is.EqualTo(local.ToUniversalTime()));
    }

    [Test]
    public void NonexistentTimeIsReportedWithIndex()
    {
        var input = CreateInput(Warsaw, Unspecified(2025, 3, 30, 1, 0), Unspecified(2025, 3, 30, 2, 30));

        var ex = Assert.Throws<ValidationException>(() => RequestBuilder.Build(input));

        Assert.That(ex.Message, Does.Contain("LogEvents[1]").And.Contain("does not exist").And.Contain(Warsaw));
        Assert.That(ex.Message, Does.Not.Contain("LogEvents[0]"));
    }

    [Test]
    public void AmbiguousTimeIsTreatedAsStandardTime()
    {
        var request = RequestBuilder.Build(CreateInput(Warsaw, Unspecified(2025, 10, 26, 2, 30)));

        Assert.That(request.LogEvents[0].Timestamp, Is.EqualTo(new DateTime(2025, 10, 26, 1, 30, 0, DateTimeKind.Utc)));
    }

    [Test]
    public void UnknownTimeZoneFailsValidation()
    {
        var input = CreateInput("Nope/Zone", Unspecified(2025, 1, 31, 12, 0));

        var ex = Assert.Throws<ValidationException>(() => ValidationHandler.Run(input));

        Assert.That(ex.Message, Does.Contain("Time zone 'Nope/Zone' was not found"));
    }

    private static DateTime Unspecified(int year, int month, int day, int hour, int minute) =>
        new(year, month, day, hour, minute, 0, DateTimeKind.Unspecified);

    private static Input CreateInput(string timeZone, params DateTime[] timestamps) => new()
    {
        LogGroupName = "group",
        LogStreamName = "stream",
        TimeZone = timeZone,
        LogEvents = timestamps.Select(t => new LogEntry { Message = "message", Timestamp = t }).ToArray(),
    };
}
