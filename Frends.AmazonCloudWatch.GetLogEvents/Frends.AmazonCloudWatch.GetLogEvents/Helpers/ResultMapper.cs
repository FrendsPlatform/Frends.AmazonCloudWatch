using Amazon.CloudWatchLogs.Model;
using LogRecord = Frends.AmazonCloudWatch.GetLogEvents.Definitions.LogRecord;

namespace Frends.AmazonCloudWatch.GetLogEvents.Helpers;

internal static class ResultMapper
{
    internal static LogRecord Map(OutputLogEvent logEvent) => new()
    {
        Message = logEvent.Message,
        Timestamp = ToUtc(logEvent.Timestamp),
        IngestionTime = ToUtc(logEvent.IngestionTime),
    };

    private static DateTime ToUtc(DateTime? value) =>
        value.HasValue ? DateTime.SpecifyKind(value.Value.ToUniversalTime(), DateTimeKind.Utc) : default;
}
