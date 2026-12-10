using System.Text.RegularExpressions;
using Amazon;
using Amazon.CloudWatchLogs;
using Amazon.Runtime;
using Amazon.Runtime.CredentialManagement;
using Amazon.Runtime.Credentials;
using Frends.AmazonCloudWatch.RunLogsInsightsQuery.Definitions;
using Frends.AmazonCloudWatch.RunLogsInsightsQuery.Enums;

namespace Frends.AmazonCloudWatch.RunLogsInsightsQuery.Helpers;

internal static partial class ClientFactory
{
    internal static IAmazonCloudWatchLogs Create(Connection connection)
    {
        var region = GetRegion(connection.Region);
        var credentials = GetCredentials(connection);

        if (credentials == null)
            return region == null ? new AmazonCloudWatchLogsClient() : new AmazonCloudWatchLogsClient(region);

        return region == null
            ? new AmazonCloudWatchLogsClient(credentials)
            : new AmazonCloudWatchLogsClient(credentials, region);
    }

    internal static RegionEndpoint GetRegion(Region region)
    {
        if (region == Region.Undefined) return null;

        var systemName = RegionNameRegex()
            .Replace(region.ToString(), "-")
            .ToLowerInvariant();
        return RegionEndpoint.GetBySystemName(systemName);
    }

    [GeneratedRegex("(?<=[a-z])(?=[A-Z0-9])")]
    private static partial Regex RegionNameRegex();

    private static AWSCredentials GetCredentials(Connection connection) => connection.AuthenticationType switch
    {
        AuthenticationType.DefaultCredentialChain => null,
        AuthenticationType.AccessKey => GetKeyCredentials(connection),
        AuthenticationType.AssumeRole => GetAssumeRoleCredentials(connection),
        AuthenticationType.AwsProfile => GetProfileCredentials(connection),
        _ => throw new ArgumentOutOfRangeException(
            nameof(connection),
            connection.AuthenticationType,
            "Unsupported authentication type."),
    };

    private static AWSCredentials GetKeyCredentials(Connection connection) =>
        string.IsNullOrWhiteSpace(connection.SessionToken)
            ? new BasicAWSCredentials(connection.AccessKeyId, connection.SecretAccessKey)
            : new SessionAWSCredentials(connection.AccessKeyId, connection.SecretAccessKey, connection.SessionToken);

    private static AssumeRoleAWSCredentials GetAssumeRoleCredentials(Connection connection)
    {
        var hasKey = !string.IsNullOrWhiteSpace(connection.AccessKeyId);
        var hasSecret = !string.IsNullOrWhiteSpace(connection.SecretAccessKey);
        if (hasKey != hasSecret)
            throw new ArgumentException("AccessKeyId and SecretAccessKey must be provided together.");

        var source = hasKey ? GetKeyCredentials(connection) : DefaultAWSCredentialsIdentityResolver.GetCredentials();

        return new AssumeRoleAWSCredentials(
            source,
            connection.RoleArn,
            connection.RoleSessionName,
            new AssumeRoleAWSCredentialsOptions
            {
                ExternalId = string.IsNullOrWhiteSpace(connection.ExternalId) ? null : connection.ExternalId,
                DurationSeconds = connection.DurationSeconds,
            });
    }

    private static AWSCredentials GetProfileCredentials(Connection connection)
    {
        var chain = string.IsNullOrWhiteSpace(connection.ProfilesLocation)
            ? new CredentialProfileStoreChain()
            : new CredentialProfileStoreChain(connection.ProfilesLocation);

        return !chain.TryGetAWSCredentials(connection.ProfileName, out var credentials)
            ? throw new ArgumentException($"Could not load credentials for profile '{connection.ProfileName}'.")
            : credentials;
    }
}
