using Amazon.CloudWatch;
using Amazon.CloudWatch.Model;
using Frends.AmazonCloudWatch.ListMetrics.Definitions;

namespace Frends.AmazonCloudWatch.ListMetrics.Helpers;

internal static class RequestBuilder
{
    internal static ListMetricsRequest Build(Input input) => new()
    {
        Namespace = NullIfEmpty(input.Namespace),
        MetricName = NullIfEmpty(input.MetricName),
        Dimensions = input.Dimensions is { Length: > 0 }
            ? input.Dimensions.Select(d => new Amazon.CloudWatch.Model.DimensionFilter { Name = d.Name, Value = NullIfEmpty(d.Value) }).ToList()
            : null,
        RecentlyActive = input.RecentlyActive ? RecentlyActive.PT3H : null,
        IncludeLinkedAccounts = input.IncludeLinkedAccounts,

        OwningAccount = input.IncludeLinkedAccounts ? NullIfEmpty(input.OwningAccount) : null,
        NextToken = NullIfEmpty(input.NextToken),
    };

    private static string NullIfEmpty(string value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
