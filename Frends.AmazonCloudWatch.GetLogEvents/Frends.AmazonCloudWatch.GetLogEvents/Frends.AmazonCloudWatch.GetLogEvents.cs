using System.ComponentModel;
using Amazon.CloudWatchLogs;
using Frends.AmazonCloudWatch.GetLogEvents.Definitions;
using Frends.AmazonCloudWatch.GetLogEvents.Helpers;

namespace Frends.AmazonCloudWatch.GetLogEvents;

/// <summary>
/// Task Class for Amazon CloudWatch operations.
/// </summary>
public static class AmazonCloudWatch
{
    /// <summary>
    /// Frends task to retrieve log events from an existing CloudWatch Logs log stream.
    /// [Documentation](https://tasks.frends.com/tasks/frends-tasks/Frends-AmazonCloudWatch-GetLogEvents)
    /// </summary>
    /// <param name="input">Essential parameters.</param>
    /// <param name="connection">Connection parameters.</param>
    /// <param name="options">Additional parameters.</param>
    /// <param name="cancellationToken">A cancellation token provided by Frends Platform.</param>
    /// <returns>object { bool Success, object[] Events { string Message, DateTime Timestamp, DateTime IngestionTime }, object Error { string Message, Exception AdditionalInfo } }</returns>
    public static async Task<Result> GetLogEvents(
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

            using var client = clientFactory(connection);
            var events = new List<LogRecord>();
            string token = null;

            while (events.Count < input.Limit)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var request = RequestBuilder.Build(input, input.Limit - events.Count, token);
                var response = await client.GetLogEventsAsync(request, cancellationToken);

                var pageEvents = (response.Events ?? []).Select(ResultMapper.Map);
                events.AddRange(input.StartFromHead ? pageEvents : pageEvents.Reverse());

                // CloudWatch returns the same token when the end of the stream is reached.
                var nextToken = input.StartFromHead ? response.NextForwardToken : response.NextBackwardToken;
                if (string.IsNullOrEmpty(nextToken) || nextToken == token) break;
                token = nextToken;
            }

            return new Result
            {
                Success = true,
                Events = [.. events.Take(input.Limit)],
                Error = null,
            };
        }
        catch (Exception ex)
        {
            return ex.Handle(options);
        }
    }
}
