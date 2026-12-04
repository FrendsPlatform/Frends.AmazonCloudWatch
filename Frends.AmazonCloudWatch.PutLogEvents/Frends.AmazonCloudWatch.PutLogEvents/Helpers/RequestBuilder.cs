using Amazon.CloudWatchLogs.Model;
using Frends.AmazonCloudWatch.PutLogEvents.Definitions;

namespace Frends.AmazonCloudWatch.PutLogEvents.Helpers;

internal static class RequestBuilder
{
    /// <summary>
    /// Builds the request with events in the input order, so request indexes match Input.LogEvents indexes.
    /// </summary>
    internal static PutLogEventsRequest Build(Input input)
    {
        var timeZone = string.IsNullOrWhiteSpace(input.TimeZone)
            ? TimeZoneInfo.Utc
            : TimeZoneInfo.FindSystemTimeZoneById(input.TimeZone);

        var errors = new List<string>();
        var events = input.LogEvents
            .Select((e, i) => ToEvent(e, i, timeZone, errors))
            .ToList();

        if (errors.Count > 0)
            throw new System.ComponentModel.DataAnnotations.ValidationException($"Validation failed:\n{string.Join("\n", errors)}");

        return new PutLogEventsRequest
        {
            LogGroupName = input.LogGroupName,
            LogStreamName = input.LogStreamName,
            LogEvents = events,
        };
    }

    private static InputLogEvent ToEvent(LogEntry logEvent, int index, TimeZoneInfo timeZone, List<string> errors)
    {
        var timestamp = logEvent.Timestamp.Value;
        if (timestamp.Kind == DateTimeKind.Unspecified && timeZone.IsInvalidTime(timestamp))
        {
            errors.Add($"Input.LogEvents[{index}]: Timestamp {timestamp:yyyy-MM-dd HH:mm:ss} does not exist in time zone '{timeZone.Id}' (skipped by a daylight saving change).");
            return null;
        }

        return new InputLogEvent
        {
            Message = logEvent.Message,
            Timestamp = ToUtc(timestamp, timeZone),
        };
    }

    private static DateTime ToUtc(DateTime timestamp, TimeZoneInfo timeZone) =>
        timestamp.Kind == DateTimeKind.Unspecified
            ? TimeZoneInfo.ConvertTimeToUtc(timestamp, timeZone)
            : timestamp.ToUniversalTime();
}
