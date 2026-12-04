namespace Frends.AmazonCloudWatch.PutLogEvents.Definitions;

/// <summary>
/// Result of the task.
/// </summary>
public class Result
{
    /// <summary>
    /// Indicates if the task completed successfully.
    /// </summary>
    /// <example>true</example>
    public bool Success { get; set; }

    /// <summary>
    /// Number of log events accepted and stored by CloudWatch.
    /// Zero if the request failed. If only some events were rejected, this is the number of accepted events.
    /// </summary>
    /// <example>3</example>
    public int EventsSent { get; set; }

    /// <summary>
    /// Events rejected by CloudWatch and not stored, in the order of Input.LogEvents. Empty when no events were rejected.
    /// When this list is not empty, Success is false, but all other events were stored,
    /// so only the events listed here should be sent again (after fixing their timestamps) to avoid duplicates.
    /// </summary>
    /// <example>[{ Index = 4, Message = "Order 42 processed", Timestamp = 2025-01-31T12:00:00Z, Reason = RejectionReason.Expired }]</example>
    public RejectedLogEvent[] RejectedEvents { get; set; } = [];

    /// <summary>
    /// Error that occurred during task execution.
    /// </summary>
    /// <example>object { string Message, Exception AdditionalInfo }</example>
    public Error Error { get; set; }
}
