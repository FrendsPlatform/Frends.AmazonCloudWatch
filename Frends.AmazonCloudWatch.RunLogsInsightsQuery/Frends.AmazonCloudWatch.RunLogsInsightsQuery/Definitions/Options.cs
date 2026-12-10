using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Frends.AmazonCloudWatch.RunLogsInsightsQuery.Definitions;

/// <summary>
/// Additional parameters.
/// </summary>
public class Options
{
    /// <summary>
    /// Maximum time in seconds to wait for the query to complete, 1 to 3600.
    /// When the time runs out, the task stops the query in CloudWatch and fails with a timeout error.
    /// </summary>
    /// <example>300</example>
    [DefaultValue(300)]
    [Range(1, 3600, ErrorMessage = "TimeoutSeconds must be between 1 and 3600.")]
    public int TimeoutSeconds { get; set; } = 300;

    /// <summary>
    /// Time in milliseconds to wait between checks of the query status, 200 to 60000.
    /// CloudWatch allows only a few status checks per second per account and Region,
    /// so a short interval used by many parallel Processes can lead to throttling.
    /// </summary>
    /// <example>1000</example>
    [DefaultValue(1000)]
    [Range(200, 60000, ErrorMessage = "PollingIntervalMilliseconds must be between 200 and 60000.")]
    public int PollingIntervalMilliseconds { get; set; } = 1000;

    /// <summary>
    /// Whether to throw an error on failure.
    /// </summary>
    /// <example>true</example>
    [DefaultValue(true)]
    public bool ThrowErrorOnFailure { get; set; } = true;

    /// <summary>
    /// Overrides the error message on failure.
    /// </summary>
    /// <example>Custom error message</example>
    [DisplayFormat(DataFormatString = "Text")]
    [DefaultValue("")]
    public string ErrorMessageOnFailure { get; set; } = string.Empty;
}
