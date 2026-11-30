namespace Frends.AmazonCloudWatch.ListMetrics.Definitions;

/// <summary>
/// Name and value pair that is part of the identity of a metric.
/// </summary>
public class Dimension
{
    /// <summary>
    /// Name of the dimension.
    /// </summary>
    /// <example>InstanceId</example>
    public string Name { get; set; }

    /// <summary>
    /// Value of the dimension.
    /// </summary>
    /// <example>i-1234567890abcdef0</example>
    public string Value { get; set; }
}
