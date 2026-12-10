using Frends.AmazonCloudWatch.PutLogEvents.Definitions;

namespace Frends.AmazonCloudWatch.PutLogEvents.Helpers;

internal class RejectedEventsException : Exception
{
    internal RejectedEventsException(RejectedLogEvent[] rejectedEvents, int acceptedCount)
        : base(BuildMessage(rejectedEvents, acceptedCount))
    {
        RejectedEvents = rejectedEvents;
        AcceptedCount = acceptedCount;
    }

    internal RejectedLogEvent[] RejectedEvents { get; }

    internal int AcceptedCount { get; }

    private static string BuildMessage(RejectedLogEvent[] rejectedEvents, int acceptedCount)
    {
        var details = string.Join(", ", rejectedEvents.Select(e => $"{e.Index} ({e.Reason})"));
        return $"CloudWatch rejected {rejectedEvents.Length} of {rejectedEvents.Length + acceptedCount} log events; the remaining events were stored. "
               + $"Rejected Input.LogEvents indexes: {details}.";
    }
}
