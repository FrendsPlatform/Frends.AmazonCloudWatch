using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using Input = Frends.AmazonCloudWatch.RunLogsInsightsQuery.Definitions.Input;

namespace Frends.AmazonCloudWatch.RunLogsInsightsQuery.Helpers;

internal static class RequestBuilder
{
    internal static StartQueryRequest BuildStartQuery(Input input) => new()
    {
        QueryString = input.QueryString,
        QueryLanguage = QueryLanguage.CWLI,
        LogGroupIdentifiers = [.. input.LogGroupNames.Select(name => name.Trim())],
        StartTime = input.StartTime.HasValue ? ToEpochSeconds(input.StartTime.Value) : 0,
        EndTime = input.EndTime.HasValue ? ToEpochSeconds(input.EndTime.Value) : ToEpochSeconds(DateTime.UtcNow),
        Limit = input.Limit,
    };

    /// <summary>
    /// Builds a request for the status and results of the query. The token is null for the first page.
    /// </summary>
    internal static GetQueryResultsRequest BuildGetQueryResults(string queryId, string nextToken = null) => new()
    {
        QueryId = queryId,
        NextToken = nextToken,
    };

    internal static long ToEpochSeconds(DateTime timestamp) =>
        new DateTimeOffset(ToUtc(timestamp)).ToUnixTimeSeconds();

    // The AWS SDK treats DateTimeKind.Unspecified as local time of the machine, which would make
    // the queried range depend on the Agent's time zone. Unspecified is therefore treated as UTC.
    private static DateTime ToUtc(DateTime timestamp) =>
        timestamp.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(timestamp, DateTimeKind.Utc)
            : timestamp.ToUniversalTime();
}
