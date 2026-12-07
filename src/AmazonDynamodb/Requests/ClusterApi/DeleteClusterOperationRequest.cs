using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ClusterApi;

/// <summary>
/// The inputs of the DeleteCluster operation.
/// </summary>
public sealed record DeleteClusterOperationRequest
{
    public required XAmzTargetDeleteCluster XAmzTarget { get; init; }
}
