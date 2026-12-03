namespace Frends.AmazonCloudWatch.PutLogEvents.Enums;

/// <summary>
/// Reason why CloudWatch rejected a log event.
/// </summary>
public enum RejectionReason
{
    /// <summary>
    /// The event is too old to be accepted by CloudWatch.
    /// </summary>
    TooOld,

    /// <summary>
    /// The event is too far in the future to be accepted by CloudWatch.
    /// </summary>
    TooNew,

    /// <summary>
    /// The event is older than the retention period of the log group.
    /// </summary>
    Expired,
}
