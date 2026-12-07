using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ContributorInsights;

/// <summary>
/// The inputs of the UpdateContributorInsights operation.
/// </summary>
public sealed record UpdateContributorInsightsRequest
{
    public required XAmzTargetUpdateContributorInsights XAmzTarget { get; init; }
}
