using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Frends.AmazonCloudWatch.GetLogEvents.Definitions;

/// <summary>
/// Essential parameters.
/// </summary>
public class Input
{
    /// <summary>
    /// Name of an existing log group.
    /// </summary>
    /// <example>/my-app/production</example>
    [DisplayFormat(DataFormatString = "Text")]
    [Required]
    [StringLength(512, MinimumLength = 1)]
    [RegularExpression(@"^[\.\-_/#A-Za-z0-9]+$", ErrorMessage = "Log group name can contain only letters, digits and the characters . - _ / #")]
    public string LogGroupName { get; set; }

    /// <summary>
    /// Name of an existing log stream in the log group.
    /// </summary>
    /// <example>orders-service</example>
    [DisplayFormat(DataFormatString = "Text")]
    [Required]
    [StringLength(512, MinimumLength = 1)]
    [RegularExpression(@"^[^:*]+$", ErrorMessage = "Log stream name can't contain colons or asterisks.")]
    public string LogStreamName { get; set; }

    /// <summary>
    /// Start of the time range, inclusive. Events with an earlier timestamp are not returned.
    /// Leave empty to not limit the start of the range.
    /// DateTime of unspecified kind is treated as UTC, local time is converted to UTC.
    /// </summary>
    /// <example>2025-01-31T12:00:00Z</example>
    public DateTime? StartTime { get; set; }

    /// <summary>
    /// End of the time range, exclusive. Events with a timestamp equal to or later than this are not returned.
    /// Leave empty to not limit the end of the range.
    /// DateTime of unspecified kind is treated as UTC, local time is converted to UTC.
    /// </summary>
    /// <example>2025-01-31T13:00:00Z</example>
    public DateTime? EndTime { get; set; }

    /// <summary>
    /// Maximum number of log events to return, 1 to 10000.
    /// The task follows the CloudWatch pagination until this many events are collected or the stream has no more events.
    /// </summary>
    /// <example>100</example>
    [DefaultValue(100)]
    [Range(1, 10000, ErrorMessage = "Limit must be between 1 and 10000.")]
    public int Limit { get; set; } = 100;

    /// <summary>
    /// If true, the oldest events in the time range are returned first (Events are in chronological order).
    /// If false, the newest events are returned first, so Limit selects the most recent events.
    /// </summary>
    /// <example>true</example>
    [DefaultValue(true)]
    public bool StartFromHead { get; set; } = true;
}
