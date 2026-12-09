using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Frends.AmazonCloudWatch.RunLogsInsightsQuery.Definitions;

/// <summary>
/// Essential parameters.
/// </summary>
public class Input
{
    /// <summary>
    /// Logs Insights query to run, written in the CloudWatch Logs Insights query language.
    /// The fields returned by the query (e.g. from the fields or stats command) become the columns of the result rows.
    /// </summary>
    /// <example>fields @timestamp, @message | filter @message like /ERROR/ | sort @timestamp desc</example>
    [DisplayFormat(DataFormatString = "Text")]
    [Required]
    [StringLength(10000, MinimumLength = 1)]
    public string QueryString { get; set; }

    /// <summary>
    /// Log groups to query, 1 to 50. Each entry is a log group name or a log group ARN.
    /// Use the ARN to query a log group of a source account from a monitoring account.
    /// </summary>
    /// <example>["/my-app/production", "arn:aws:logs:eu-north-1:123456789012:log-group:/my-app/staging"]</example>
    [Required]
    [MinLength(1, ErrorMessage = "At least one log group must be given.")]
    [MaxLength(50, ErrorMessage = "At most 50 log groups can be queried at once.")]
    public string[] LogGroupNames { get; set; }

    /// <summary>
    /// Start of the time range to query, inclusive. CloudWatch uses second precision, fractions of a second are ignored.
    /// DateTime of unspecified kind is treated as UTC, local time is converted to UTC.
    /// </summary>
    /// <example>2025-01-31T12:00:00Z</example>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// End of the time range to query, inclusive. Must be later than StartTime.
    /// CloudWatch uses second precision, fractions of a second are ignored.
    /// DateTime of unspecified kind is treated as UTC, local time is converted to UTC.
    /// </summary>
    /// <example>2025-01-31T13:00:00Z</example>
    public DateTime EndTime { get; set; }

    /// <summary>
    /// Maximum number of rows to return, 1 to 10000.
    /// The task follows the CloudWatch pagination until this many rows are collected or the query has no more rows.
    /// A limit command in the query string can further reduce the number of rows.
    /// </summary>
    /// <example>100</example>
    [DefaultValue(100)]
    [Range(1, 10000, ErrorMessage = "Limit must be between 1 and 10000.")]
    public int Limit { get; set; } = 100;
}
