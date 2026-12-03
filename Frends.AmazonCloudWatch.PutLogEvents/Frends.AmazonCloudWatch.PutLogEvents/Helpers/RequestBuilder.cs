using Amazon.CloudWatchLogs.Model;
using Input = Frends.AmazonCloudWatch.PutLogEvents.Definitions.Input;
using LogEntry = Frends.AmazonCloudWatch.PutLogEvents.Definitions.LogEntry;

namespace Frends.AmazonCloudWatch.PutLogEvents.Helpers;

internal static class RequestBuilder
{
    /// <summary>
    /// Builds the request with events in the input order, so request indexes match Input.LogEvents indexes.
    /// </summary>
    internal static PutLogEventsRequest Build(Input input) => new()
    {
        LogGroupName = input.LogGroupName,
        LogStreamName = input.LogStreamName,
        LogEvents = input.LogEvents.Select(ToEvent).ToList(),
    };

    private static InputLogEvent ToEvent(LogEntry logEvent) => new()
    {
        Message = logEvent.Message,
        Timestamp = ToUtc(logEvent.Timestamp.Value),
    };

    // The AWS SDK treats DateTimeKind.Unspecified as local time of the machine, which would make
    // the stored time depend on the Agent's time zone. Unspecified is therefore treated as UTC.
    private static DateTime ToUtc(DateTime timestamp) =>
        timestamp.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(timestamp, DateTimeKind.Utc)
            : timestamp.ToUniversalTime();
}
