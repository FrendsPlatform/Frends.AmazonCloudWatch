using System.ComponentModel.DataAnnotations;
using Frends.AmazonCloudWatch.PutLogEvents.Attributes;

namespace Frends.AmazonCloudWatch.PutLogEvents.Definitions;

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
    /// Log events published in a single request, 1 to 10000 items.
    /// The events are sent as given, the task does not sort them. CloudWatch fails the whole request
    /// (nothing is stored) when:
    /// - the events are not in chronological order by Timestamp,
    /// - the events span more than 24 hours,
    /// - the total size exceeds 1 MB (sum of the UTF-8 messages plus 26 bytes per event).
    /// </summary>
    /// <example>[{ Message = "Order 42 processed", Timestamp = DateTime.UtcNow }]</example>
    [Required]
    [MinLength(1, ErrorMessage = "At least one log event is required.")]
    [MaxLength(10000, ErrorMessage = "A single request can contain at most 10000 log events.")]
    public LogEntry[] LogEvents { get; set; }

    /// <summary>
    /// Optional time zone of timestamps that have no time zone information
    /// (DateTime kind Unspecified, e.g. values from a database or JSON without "Z" or an offset).
    /// If empty, such timestamps are treated as UTC. Timestamps that are already UTC or local are not affected.
    /// </summary>
    /// <example>Europe/Warsaw</example>
    [DisplayFormat(DataFormatString = "Text")]
    [TimeZoneId]
    public string TimeZone { get; set; }
}
