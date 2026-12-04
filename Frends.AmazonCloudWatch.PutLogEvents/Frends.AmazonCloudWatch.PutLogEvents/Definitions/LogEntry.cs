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
    [Required(AllowEmptyStrings = true)]
    [MinLength(1)]
    public string Message { get; set; }

    /// <summary>
    /// Time of the event.
    /// UTC and local times are converted to UTC as they are. A time without time zone information
    /// (DateTime kind Unspecified) is interpreted in Input.TimeZone, or as UTC when Input.TimeZone is empty.
    /// </summary>
    /// <example>2025-01-31T12:00:00Z</example>
    [Required]
    public DateTime? Timestamp { get; set; }
}
