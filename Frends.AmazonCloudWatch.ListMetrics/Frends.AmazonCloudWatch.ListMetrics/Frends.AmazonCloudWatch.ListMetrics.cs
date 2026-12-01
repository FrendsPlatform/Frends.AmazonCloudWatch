using System.ComponentModel;
using Amazon.CloudWatch;
using Frends.AmazonCloudWatch.ListMetrics.Definitions;
using Frends.AmazonCloudWatch.ListMetrics.Helpers;

namespace Frends.AmazonCloudWatch.ListMetrics;

/// <summary>
/// Task Class for AmazonCloudWatch operations.
/// </summary>
public static class AmazonCloudWatch
{
    /// <summary>
    /// Lists metrics available in Amazon CloudWatch, one page per call.
    /// [Documentation](https://tasks.frends.com/tasks/frends-tasks/Frends-AmazonCloudWatch-ListMetrics)
    /// </summary>
    /// <param name="input">Essential parameters.</param>
    /// <param name="connection">Connection parameters.</param>
    /// <param name="options">Additional parameters.</param>
    /// <param name="cancellationToken">A cancellation token provided by Frends Platform.</param>
    /// <returns>object { bool Success, List&lt;object&gt; Metrics { string Namespace, string MetricName, List&lt;object&gt; Dimensions { string Name, string Value }, string OwningAccount }, string NextToken, object Error { string Message, Exception AdditionalInfo } }</returns>
    public static async Task<Result> ListMetrics(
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
        Func<Connection, IAmazonCloudWatch> clientFactory,
        CancellationToken cancellationToken)
    {
        try
        {
            ValidationHandler.Run(input, connection, options);

            cancellationToken.ThrowIfCancellationRequested();

            var request = RequestBuilder.Build(input);
            using var client = clientFactory(connection);
            var response = await client.ListMetricsAsync(request, cancellationToken);

            return ResultMapper.Map(response);
        }
        catch (Exception ex)
        {
            return ex.Handle(options);
        }
    }
}
