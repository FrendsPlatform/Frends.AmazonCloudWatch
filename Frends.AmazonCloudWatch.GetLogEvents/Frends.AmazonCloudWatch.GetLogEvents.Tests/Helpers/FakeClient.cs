using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using NSubstitute;

namespace Frends.AmazonCloudWatch.GetLogEvents.Tests.Helpers;

internal class FakeClient
{
    internal FakeClient(GetLogEventsResponse[] pages)
    {
        var queue = new Queue<GetLogEventsResponse>(pages);
        Client = Substitute.For<IAmazonCloudWatchLogs>();
        Client.GetLogEventsAsync(Arg.Any<GetLogEventsRequest>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                Requests.Add(call.Arg<GetLogEventsRequest>());
                return Task.FromResult(queue.Dequeue());
            });
    }

    internal IAmazonCloudWatchLogs Client { get; }

    internal List<GetLogEventsRequest> Requests { get; } = [];
}
