using Amazon.CloudWatchLogs.Model;
using Newtonsoft.Json.Linq;
using QueryStatistics = Frends.AmazonCloudWatch.RunLogsInsightsQuery.Definitions.QueryStatistics;

namespace Frends.AmazonCloudWatch.RunLogsInsightsQuery.Helpers;

internal static class ResultMapper
{
    // Internal pointer to the log event, only meaningful for GetLogRecord, so it is not exposed.
    private const string PointerField = "@ptr";

    internal static JObject MapRow(IEnumerable<ResultField> fields)
    {
        var row = new JObject();
        foreach (var field in fields ?? [])
        {
            if (string.IsNullOrEmpty(field?.Field) || field.Field == PointerField) continue;
            row[field.Field] = field.Value;
        }

        return row;
    }

    internal static QueryStatistics MapStatistics(Amazon.CloudWatchLogs.Model.QueryStatistics statistics) => new()
    {
        RecordsMatched = statistics?.RecordsMatched ?? 0,
        RecordsScanned = statistics?.RecordsScanned ?? 0,
        BytesScanned = statistics?.BytesScanned ?? 0,
        LogGroupsScanned = statistics?.LogGroupsScanned ?? 0,
        EstimatedRecordsSkipped = statistics?.EstimatedRecordsSkipped ?? 0,
        EstimatedBytesSkipped = statistics?.EstimatedBytesSkipped ?? 0,
    };
}
