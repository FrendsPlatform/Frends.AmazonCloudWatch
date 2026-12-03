using Amazon.CloudWatchLogs.Model;
using Input = Frends.AmazonCloudWatch.GetLogEvents.Definitions.Input;

namespace Frends.AmazonCloudWatch.GetLogEvents.Helpers;

internal static class RequestBuilder
{
    /// <summary>
    /// Builds a request for one page. The token is null for the first page.
    /// </summary>
    internal static GetLogEventsRequest Build(Input input, int pageSize, string nextToken) => new()
    {
        LogGroupName = input.LogGroupName,
        LogStreamName = input.LogStreamName,
        StartTime = input.StartTime.HasValue ? ToUtc(input.StartTime.Value) : null,
        EndTime = input.EndTime.HasValue ? ToUtc(input.EndTime.Value) : null,
        StartFromHead = input.StartFromHead,
        Limit = pageSize,
        NextToken = nextToken,
    };

    // The AWS SDK treats DateTimeKind.Unspecified as local time of the machine, which would make
    // the queried range depend on the Agent's time zone. Unspecified is therefore treated as UTC.
    private static DateTime ToUtc(DateTime timestamp) =>
        timestamp.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(timestamp, DateTimeKind.Utc)
            : timestamp.ToUniversalTime();
}
