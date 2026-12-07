using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ClusterApi;

/// <summary>
/// The inputs of the UpdateCluster operation.
/// </summary>
public sealed record UpdateClusterOperationRequest
{
    public required XAmzTargetUpdateCluster XAmzTarget { get; init; }
}
