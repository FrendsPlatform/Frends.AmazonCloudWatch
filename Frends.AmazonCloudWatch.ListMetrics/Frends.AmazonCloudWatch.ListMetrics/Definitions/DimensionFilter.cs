using System.ComponentModel.DataAnnotations;

namespace Frends.AmazonCloudWatch.ListMetrics.Definitions;

/// <summary>
/// Dimension used to filter the listed metrics.
/// </summary>
public class DimensionFilter
{
    /// <summary>
    /// Name of the dimension.
    /// </summary>
    /// <example>InstanceId</example>
    [DisplayFormat(DataFormatString = "Text")]
    public string Name { get; set; }

    /// <summary>
    /// Value of the dimension. Leave empty to match any value.
    /// </summary>
    /// <example>i-1234567890abcdef0</example>
    [DisplayFormat(DataFormatString = "Text")]
    public string Value { get; set; }
}
