using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Operations;

/// <summary>
/// The inputs of the IncreaseReplicationFactor2 operation.
/// </summary>
public sealed record IncreaseReplicationFactor2Request
{
    public required XAmzTargetIncreaseReplicationFactor XAmzTarget { get; init; }
}
