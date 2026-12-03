using System.ComponentModel;
using Amazon.CloudWatchLogs;
using Frends.AmazonCloudWatch.PutLogEvents.Definitions;
using Frends.AmazonCloudWatch.PutLogEvents.Helpers;

namespace Frends.AmazonCloudWatch.PutLogEvents;

/// <summary>
/// Task Class for AmazonCloudWatch operations.
/// </summary>
public static class AmazonCloudWatch
{
    /// <summary>
    /// Frends task to send log events to an existing CloudWatch Logs log stream.
    /// [Documentation](https://tasks.frends.com/tasks/frends-tasks/Frends-AmazonCloudWatch-PutLogEvents)
    /// </summary>
    /// <param name="input">Essential parameters.</param>
    /// <param name="connection">Connection parameters.</param>
    /// <param name="options">Additional parameters.</param>
    /// <param name="cancellationToken">A cancellation token provided by Frends Platform.</param>
    /// <returns>object { bool Success, int EventsSent, object[] RejectedEvents { int Index, string Message, DateTime Timestamp, RejectionReason Reason }, object Error { string Message, Exception AdditionalInfo } }</returns>
    public static async Task<Result> PutLogEvents(
        [PropertyTab] Input input,
        [PropertyTab] Connection connection,
        [PropertyTab] Options options,
        CancellationToken cancellationToken)
    {
        return await Execute(input, connection, options, ClientFactory.Create, cancellationToken);
    }

    internal static async Task<Result> Execute(
        Input input,
        Connection connection,
        Options options,
        Func<Connection, IAmazonCloudWatchLogs> clientFactory,
        CancellationToken cancellationToken)
    {
        try
        {
            ValidationHandler.Run(input, connection, options);

            cancellationToken.ThrowIfCancellationRequested();

            var request = RequestBuilder.Build(input);
            using var client = clientFactory(connection);
            var response = await client.PutLogEventsAsync(request, cancellationToken);

            var rejected = RejectedEventsMapper.Map(response.RejectedLogEventsInfo, request.LogEvents);
            if (rejected.Length > 0)
                throw new RejectedEventsException(rejected, request.LogEvents.Count - rejected.Length);

            return new Result
            {
                Success = true,
                EventsSent = request.LogEvents.Count,
                Error = null,
            };
        }
        catch (RejectedEventsException ex) when (!options.ThrowErrorOnFailure)
        {
            var result = ex.Handle(options);
            result.EventsSent = ex.AcceptedCount;
            result.RejectedEvents = ex.RejectedEvents;
            return result;
        }
        catch (Exception ex)
        {
            return ex.Handle(options);
        }
    }
}
