using Frends.AmazonCloudWatch.PutLogEvents.Enums;

namespace Frends.AmazonCloudWatch.PutLogEvents.Definitions;

/// <summary>
/// A log event that was rejected by CloudWatch and was not stored.
/// </summary>
public class RejectedLogEvent
{
    /// <summary>
    /// Position of the event in Input.LogEvents (zero-based).
    /// </summary>
    /// <example>4</example>
    public int Index { get; set; }

    /// <summary>
    /// Content of the rejected event.
    /// </summary>
    /// <example>Order 42 processed</example>
    public string Message { get; set; }

    /// <summary>
    /// Timestamp sent to CloudWatch, in UTC.
    /// </summary>
    /// <example>2025-01-31T12:00:00Z</example>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Reason why CloudWatch rejected the event.
    /// </summary>
    /// <example>RejectionReason.Expired</example>
    public RejectionReason Reason { get; set; }
}
