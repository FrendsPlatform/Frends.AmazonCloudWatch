namespace Frends.AmazonCloudWatch.GetLogEvents.Definitions;

/// <summary>
/// A single log event read from CloudWatch Logs.
/// </summary>
public class LogRecord
{
    /// <summary>
    /// Content of the log event.
    /// </summary>
    /// <example>Order 42 processed</example>
    public string Message { get; set; }

    /// <summary>
    /// Time of the event, in UTC.
    /// </summary>
    /// <example>2025-01-31T12:00:00Z</example>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Time when CloudWatch received the event, in UTC.
    /// </summary>
    /// <example>2025-01-31T12:00:01Z</example>
    public DateTime IngestionTime { get; set; }
}
