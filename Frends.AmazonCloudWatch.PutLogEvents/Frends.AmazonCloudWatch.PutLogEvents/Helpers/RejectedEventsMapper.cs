using Amazon.CloudWatchLogs.Model;
using Frends.AmazonCloudWatch.PutLogEvents.Enums;
using RejectedLogEvent = Frends.AmazonCloudWatch.PutLogEvents.Definitions.RejectedLogEvent;

namespace Frends.AmazonCloudWatch.PutLogEvents.Helpers;

internal static class RejectedEventsMapper
{
    /// <summary>
    /// Translates the index ranges returned by CloudWatch into the list of rejected events.
    /// The request keeps the input order, so the request index equals the Input.LogEvents index.
    /// </summary>
    internal static RejectedLogEvent[] Map(RejectedLogEventsInfo info, IReadOnlyList<InputLogEvent> sentEvents)
    {
        if (info == null) return [];

        var rejected = new List<RejectedLogEvent>();
        for (var i = 0; i < sentEvents.Count; i++)
        {
            var reason = GetReason(info, i);
            if (reason == null) continue;

            rejected.Add(new RejectedLogEvent
            {
                Index = i,
                Message = sentEvents[i].Message,
                Timestamp = sentEvents[i].Timestamp ?? default,
                Reason = reason.Value,
            });
        }

        return rejected.ToArray();
    }

    private static RejectionReason? GetReason(RejectedLogEventsInfo info, int index)
    {
        if (info.TooNewLogEventStartIndex is { } tooNewStart && index >= tooNewStart)
            return RejectionReason.TooNew;
        if (info.TooOldLogEventEndIndex is { } tooOldEnd && index < tooOldEnd)
            return RejectionReason.TooOld;
        if (info.ExpiredLogEventEndIndex is { } expiredEnd && index < expiredEnd)
            return RejectionReason.Expired;
        return null;
    }
}
