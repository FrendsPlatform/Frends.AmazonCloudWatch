using Newtonsoft.Json.Linq;

namespace Frends.AmazonCloudWatch.RunLogsInsightsQuery.Definitions;

/// <summary>
/// Result of the task.
/// </summary>
public class Result
{
    /// <summary>
    /// Indicates if the task completed successfully.
    /// </summary>
    /// <example>true</example>
    public bool Success { get; set; }

    /// <summary>
    /// ID of the query in CloudWatch Logs. Null if the query could not be started.
    /// </summary>
    /// <example>12ab3456-12ab-123a-789e-1234567890ab</example>
    public string QueryId { get; set; }

    /// <summary>
    /// Result rows of the query (JArray of JObjects), at most Input.Limit.
    /// Each row is an object whose properties are the fields returned by the query, so the columns depend on the query.
    /// All values are returned as text, e.g. numbers from the stats command and timestamps in the format yyyy-MM-dd HH:mm:ss.fff (UTC).
    /// A field missing from a row has no value in that row. The internal @ptr field is not returned.
    /// Empty when nothing matched or the task failed.
    /// </summary>
    /// <example>[{ "@timestamp": "2025-01-31 12:00:00.000", "@message": "ERROR Order 42 failed" }]</example>
    public dynamic Rows { get; set; } = new JArray();

    /// <summary>
    /// Statistics of the data scanned by the query. Null if the task failed.
    /// </summary>
    /// <example>{ RecordsMatched = 1, RecordsScanned = 1500, BytesScanned = 240000, LogGroupsScanned = 2, EstimatedRecordsSkipped = 0, EstimatedBytesSkipped = 0 }</example>
    public QueryStatistics Statistics { get; set; }

    /// <summary>
    /// Error that occurred during task execution.
    /// </summary>
    /// <example>object { string Message, Exception AdditionalInfo }</example>
    public Error Error { get; set; }
}
