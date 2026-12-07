using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ContributorInsights;

/// <summary>
/// The inputs of the DescribeContributorInsights operation.
/// </summary>
public sealed record DescribeContributorInsightsRequest
{
    public required XAmzTargetAmazonDynamoDbContributorInsightsApi XAmzTarget { get; init; }
}
