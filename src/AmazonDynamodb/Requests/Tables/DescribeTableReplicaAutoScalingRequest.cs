using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tables;

/// <summary>
/// The inputs of the DescribeTableReplicaAutoScaling operation.
/// </summary>
public sealed record DescribeTableReplicaAutoScalingRequest
{
    public required XAmzTargetDescribeTableReplicaAutoScaling XAmzTarget { get; init; }
}
