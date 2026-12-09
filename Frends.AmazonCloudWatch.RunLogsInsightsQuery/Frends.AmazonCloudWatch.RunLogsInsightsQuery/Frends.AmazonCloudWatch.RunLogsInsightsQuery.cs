using System.ComponentModel;
using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using Frends.AmazonCloudWatch.RunLogsInsightsQuery.Definitions;
using Frends.AmazonCloudWatch.RunLogsInsightsQuery.Helpers;
using Newtonsoft.Json.Linq;

namespace Frends.AmazonCloudWatch.RunLogsInsightsQuery;

/// <summary>
/// Task Class for Amazon CloudWatch operations.
/// </summary>
public static class AmazonCloudWatch
{
    private static readonly TimeSpan StopQueryTimeout = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Frends task to run a CloudWatch Logs Insights query over one or more log groups and return the result rows and scan statistics.
    /// [Documentation](https://tasks.frends.com/tasks/frends-tasks/Frends-AmazonCloudWatch-RunLogsInsightsQuery)
    /// </summary>
    /// <param name="input">Essential parameters.</param>
    /// <param name="connection">Connection parameters.</param>
    /// <param name="options">Additional parameters.</param>
    /// <param name="cancellationToken">A cancellation token provided by Frends Platform.</param>
    /// <returns>object { bool Success, string QueryId, JArray Rows, object Statistics { double RecordsMatched, double RecordsScanned, double BytesScanned, double LogGroupsScanned, double EstimatedRecordsSkipped, double EstimatedBytesSkipped }, object Error { string Message, Exception AdditionalInfo } }</returns>
    public static async Task<Result> RunLogsInsightsQuery(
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
            Validate(input);

            cancellationToken.ThrowIfCancellationRequested();

            using var client = clientFactory(connection);
            using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutSource.CancelAfter(TimeSpan.FromSeconds(options.TimeoutSeconds));
            var token = timeoutSource.Token;

            string queryId = null;
            try
            {
                var startResponse = await client.StartQueryAsync(RequestBuilder.BuildStartQuery(input), token);
                queryId = startResponse.QueryId;

                var completed = await WaitForCompletion(client, queryId, options.PollingIntervalMilliseconds, token);
                var rows = await CollectRows(client, queryId, completed, input.Limit, token);

                return new Result
                {
                    Success = true,
                    QueryId = queryId,
                    Rows = rows,
                    Statistics = ResultMapper.MapStatistics(completed.Statistics),
                    Error = null,
                };
            }
            catch (OperationCanceledException) when (timeoutSource.IsCancellationRequested)
            {
                await TryStopQuery(client, queryId);

                if (cancellationToken.IsCancellationRequested) throw;

                throw new TimeoutException(
                    $"Query {queryId ?? "(not started)"} did not complete within {options.TimeoutSeconds} seconds.");
            }
        }
        catch (Exception ex)
        {
            return ex.Handle(options);
        }
    }

    private static void Validate(Input input)
    {
        if (input.LogGroupNames.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Log group names can't be empty.", nameof(input));

        if (RequestBuilder.ToEpochSeconds(input.EndTime) <= RequestBuilder.ToEpochSeconds(input.StartTime))
            throw new ArgumentException("EndTime must be later than StartTime.", nameof(input));
    }

    private static async Task<GetQueryResultsResponse> WaitForCompletion(
        IAmazonCloudWatchLogs client,
        string queryId,
        int pollingIntervalMilliseconds,
        CancellationToken cancellationToken)
    {
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var response = await client.GetQueryResultsAsync(
                RequestBuilder.BuildGetQueryResults(queryId),
                cancellationToken);
            var status = response.Status?.Value;

            if (status == QueryStatus.Complete.Value) return response;

            if (status != QueryStatus.Running.Value && status != QueryStatus.Scheduled.Value)
                throw new System.InvalidOperationException($"Query {queryId} ended with status {status ?? "(none)"}.");

            await Task.Delay(pollingIntervalMilliseconds, cancellationToken);
        }
    }

    private static async Task<JArray> CollectRows(
        IAmazonCloudWatchLogs client,
        string queryId,
        GetQueryResultsResponse response,
        int limit,
        CancellationToken cancellationToken)
    {
        var rows = new JArray();
        string token = null;

        while (true)
        {
            foreach (var fields in response.Results ?? [])
            {
                if (rows.Count >= limit) break;
                rows.Add(ResultMapper.MapRow(fields));
            }

            // Guard against the same token being returned again, which would loop forever.
            var nextToken = response.NextToken;
            if (rows.Count >= limit || string.IsNullOrEmpty(nextToken) || nextToken == token) break;
            token = nextToken;

            cancellationToken.ThrowIfCancellationRequested();
            response = await client.GetQueryResultsAsync(
                RequestBuilder.BuildGetQueryResults(queryId, token),
                cancellationToken);
        }

        return rows;
    }

    // Best effort, so a query abandoned by a timeout or cancellation does not keep running in CloudWatch.
    private static async Task TryStopQuery(IAmazonCloudWatchLogs client, string queryId)
    {
        if (string.IsNullOrEmpty(queryId)) return;

        try
        {
            using var stopSource = new CancellationTokenSource(StopQueryTimeout);
            await client.StopQueryAsync(new StopQueryRequest { QueryId = queryId }, stopSource.Token);
        }
        catch (Exception)
        {
            // The original timeout or cancellation is more relevant to the caller than a failure to stop the query.
        }
    }
}
