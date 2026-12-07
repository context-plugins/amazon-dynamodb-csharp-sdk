using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ContributorInsights;

/// <summary>
/// The inputs of the ListContributorInsights operation.
/// </summary>
public sealed record ListContributorInsightsRequest
{
    public required XAmzTargetListContributorInsights XAmzTarget { get; init; }
}
