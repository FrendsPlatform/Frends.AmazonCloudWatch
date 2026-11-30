using Amazon.CloudWatch.Model;
using Dimension = Frends.AmazonCloudWatch.ListMetrics.Definitions.Dimension;
using MetricInfo = Frends.AmazonCloudWatch.ListMetrics.Definitions.MetricInfo;
using Result = Frends.AmazonCloudWatch.ListMetrics.Definitions.Result;

namespace Frends.AmazonCloudWatch.ListMetrics.Helpers;

internal static class ResultMapper
{
    internal static Result Map(ListMetricsResponse response)
    {
        // AWS returns OwningAccounts as a list mapped 1:1 to Metrics, and only for linked-account queries.
        var accounts = response.OwningAccounts ?? [];

        return new Result
        {
            Success = true,
            Metrics = (response.Metrics ?? [])
                .Select((metric, index) => new MetricInfo
                {
                    Namespace = metric.Namespace,
                    MetricName = metric.MetricName,
                    Dimensions = (metric.Dimensions ?? [])
                        .Select(d => new Dimension { Name = d.Name, Value = d.Value })
                        .ToList(),
                    OwningAccount = index < accounts.Count ? accounts[index] : null,
                })
                .ToList(),
            NextToken = response.NextToken,
            Error = null,
        };
    }
}
