namespace Frends.AmazonCloudWatch.GetLogEvents.Definitions;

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
    /// Log events read from the log stream, at most Input.Limit.
    /// In chronological order when Input.StartFromHead is true, newest first otherwise. Empty when nothing matched or the request failed.
    /// </summary>
    /// <example>[{ Message = "Order 42 processed", Timestamp = 2025-01-31T12:00:00Z, IngestionTime = 2025-01-31T12:00:01Z }]</example>
    public LogRecord[] Events { get; set; } = [];

    /// <summary>
    /// Error that occurred during task execution.
    /// </summary>
    /// <example>object { string Message, Exception AdditionalInfo }</example>
    public Error Error { get; set; }
}
