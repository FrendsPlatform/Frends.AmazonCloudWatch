using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using NSubstitute;

namespace Frends.AmazonCloudWatch.RunLogsInsightsQuery.Tests.Helpers;

internal class FakeClient
{
    internal const string QueryId = "query-1";

    /// <summary>
    /// Initializes a new instance of the <see cref="FakeClient"/> class.
    /// Returns the given GetQueryResults responses in order. The last response is repeated when the queue runs out,
    /// so a single Running response simulates a query that never completes.
    /// </summary>
    internal FakeClient(GetQueryResultsResponse[] responses)
    {
        var queue = new Queue<GetQueryResultsResponse>(responses);
        Client = Substitute.For<IAmazonCloudWatchLogs>();

        Client.StartQueryAsync(Arg.Any<StartQueryRequest>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                StartRequests.Add(call.Arg<StartQueryRequest>());
                return Task.FromResult(new StartQueryResponse { QueryId = QueryId });
            });

        Client.GetQueryResultsAsync(Arg.Any<GetQueryResultsRequest>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                ResultRequests.Add(call.Arg<GetQueryResultsRequest>());
                return Task.FromResult(queue.Count > 1 ? queue.Dequeue() : queue.Peek());
            });

        Client.StopQueryAsync(Arg.Any<StopQueryRequest>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                StopRequests.Add(call.Arg<StopQueryRequest>());
                return Task.FromResult(new StopQueryResponse { Success = true });
            });
    }

    internal IAmazonCloudWatchLogs Client { get; }

    internal List<StartQueryRequest> StartRequests { get; } = [];

    internal List<GetQueryResultsRequest> ResultRequests { get; } = [];

    internal List<StopQueryRequest> StopRequests { get; } = [];
}
