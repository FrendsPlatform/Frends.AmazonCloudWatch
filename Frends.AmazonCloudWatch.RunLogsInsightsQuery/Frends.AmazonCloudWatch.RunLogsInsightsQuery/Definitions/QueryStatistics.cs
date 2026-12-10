namespace Frends.AmazonCloudWatch.RunLogsInsightsQuery.Definitions;

/// <summary>
/// Statistics of the data scanned by a Logs Insights query.
/// </summary>
public class QueryStatistics
{
    /// <summary>
    /// Number of log events that matched the query.
    /// </summary>
    /// <example>1</example>
    public double RecordsMatched { get; set; }

    /// <summary>
    /// Number of log events scanned by the query.
    /// </summary>
    /// <example>1500</example>
    public double RecordsScanned { get; set; }

    /// <summary>
    /// Number of bytes scanned by the query.
    /// </summary>
    /// <example>240000</example>
    public double BytesScanned { get; set; }

    /// <summary>
    /// Number of log groups scanned by the query.
    /// </summary>
    /// <example>2</example>
    public double LogGroupsScanned { get; set; }

    /// <summary>
    /// Estimated number of log events skipped by CloudWatch, e.g. thanks to field indexes.
    /// </summary>
    /// <example>0</example>
    public double EstimatedRecordsSkipped { get; set; }

    /// <summary>
    /// Estimated number of bytes skipped by CloudWatch, e.g. thanks to field indexes.
    /// </summary>
    /// <example>0</example>
    public double EstimatedBytesSkipped { get; set; }
}
