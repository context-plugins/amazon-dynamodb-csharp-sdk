using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Operations;

/// <summary>
/// The inputs of the DecreaseReplicationFactor2 operation.
/// </summary>
public sealed record DecreaseReplicationFactor2Request
{
    public required XAmzTargetDecreaseReplicationFactor XAmzTarget { get; init; }
}
