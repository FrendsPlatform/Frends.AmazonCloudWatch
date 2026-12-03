using System.ComponentModel.DataAnnotations;

namespace Frends.AmazonCloudWatch.PutLogEvents.Definitions;

/// <summary>
/// A single log event.
/// </summary>
public class LogEntry
{
    /// <summary>
    /// Content of the log entry.
    /// </summary>
    /// <example>Order 42 processed</example>
    [DisplayFormat(DataFormatString = "Text")]
    [Required(AllowEmptyStrings = false)]
    public string Message { get; set; }

    /// <summary>
    /// Time of the event. Required, use for example DateTime.UtcNow for the current time.
    /// DateTime of unspecified kind is treated as UTC, local time is converted to UTC.
    /// CloudWatch rejects events older than 14 days, older than the retention period of the log group,
    /// or more than 2 hours in the future. Such events are returned in Result.RejectedEvents.
    /// </summary>
    /// <example>2025-01-31T12:00:00Z</example>
    [Required]
    public DateTime? Timestamp { get; set; }
}
