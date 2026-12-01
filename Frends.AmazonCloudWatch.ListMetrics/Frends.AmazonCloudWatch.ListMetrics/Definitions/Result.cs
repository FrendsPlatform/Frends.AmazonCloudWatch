namespace Frends.AmazonCloudWatch.ListMetrics.Definitions;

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
    /// Metrics on the returned page. Empty when nothing matches the filters.
    /// </summary>
    /// <example>[{ Namespace = "AWS/EC2", MetricName = "CPUUtilization", Dimensions = [{ Name = "InstanceId", Value = "i-1234567890abcdef0" }], OwningAccount = null }]</example>
    public List<MetricInfo> Metrics { get; set; } = [];

    /// <summary>
    /// Token to pass to Input.NextToken to get the next page. Null when there are no more pages.
    /// </summary>
    /// <example>eyJOZXh0VG9rZW4iOiJ...</example>
    public string NextToken { get; set; }

    /// <summary>
    /// Error that occurred during task execution.
    /// </summary>
    /// <example>object { string Message, Exception AdditionalInfo }</example>
    public Error Error { get; set; }
}
