namespace Frends.AmazonCloudWatch.ListMetrics.Definitions;

/// <summary>
/// Metric returned by CloudWatch.
/// </summary>
public class MetricInfo
{
    /// <summary>
    /// Namespace of the metric.
    /// </summary>
    /// <example>AWS/EC2</example>
    public string Namespace { get; set; }

    /// <summary>
    /// Name of the metric.
    /// </summary>
    /// <example>CPUUtilization</example>
    public string MetricName { get; set; }

    /// <summary>
    /// Dimensions of the metric.
    /// </summary>
    /// <example>[{ Name = "InstanceId", Value = "i-1234567890abcdef0" }]</example>
    public List<Dimension> Dimensions { get; set; } = [];

    /// <summary>
    /// ID of the source account owning the metric. Set only when Input.IncludeLinkedAccounts is used in a monitoring account.
    /// </summary>
    /// <example>123456789012</example>
    public string OwningAccount { get; set; }
}
