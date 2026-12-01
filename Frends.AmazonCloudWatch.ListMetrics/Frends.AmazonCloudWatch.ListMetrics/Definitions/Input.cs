using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Frends.AmazonCloudWatch.ListMetrics.Definitions;

/// <summary>
/// Essential parameters. All filters are optional; leave them empty to list all metrics.
/// </summary>
public class Input
{
    /// <summary>
    /// Namespace to filter by. Only exact matches are returned.
    /// </summary>
    /// <example>AWS/EC2</example>
    [DisplayFormat(DataFormatString = "Text")]
    public string Namespace { get; set; }

    /// <summary>
    /// Name of the metric to filter by. Only exact matches are returned.
    /// </summary>
    /// <example>CPUUtilization</example>
    [DisplayFormat(DataFormatString = "Text")]
    public string MetricName { get; set; }

    /// <summary>
    /// Dimensions to filter by. Only metrics having all the given dimensions are returned.
    /// Leave the value of a filter empty to match any value of that dimension.
    /// </summary>
    /// <example>[{ Name = "InstanceId", Value = "i-1234567890abcdef0" }]</example>
    public DimensionFilter[] Dimensions { get; set; }

    /// <summary>
    /// Return only metrics that have had data points published in the past three hours.
    /// </summary>
    /// <example>false</example>
    [DefaultValue(false)]
    public bool RecentlyActive { get; set; }

    /// <summary>
    /// When used in a CloudWatch cross-account monitoring account, include metrics from the linked source accounts.
    /// </summary>
    /// <example>false</example>
    [DefaultValue(false)]
    public bool IncludeLinkedAccounts { get; set; }

    /// <summary>
    /// ID of a single source account to return metrics from. Leave empty to return metrics from all linked accounts.
    /// </summary>
    /// <example>123456789012</example>
    [UIHint(nameof(IncludeLinkedAccounts), "", true)]
    [DisplayFormat(DataFormatString = "Text")]
    public string OwningAccount { get; set; }

    /// <summary>
    /// Token returned in the result of a previous call to get the next page of metrics. Leave empty to get the first page.
    /// </summary>
    /// <example>eyJOZXh0VG9rZW4iOiJ...</example>
    [DisplayFormat(DataFormatString = "Text")]
    public string NextToken { get; set; }
}
