using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tables;

/// <summary>
/// The inputs of the UpdateTableReplicaAutoScaling operation.
/// </summary>
public sealed record UpdateTableReplicaAutoScalingRequest
{
    public required XAmzTargetUpdateTableReplicaAutoScaling XAmzTarget { get; init; }
}
