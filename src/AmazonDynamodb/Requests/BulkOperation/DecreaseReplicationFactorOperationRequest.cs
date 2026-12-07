using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.BulkOperation;

/// <summary>
/// The inputs of the DecreaseReplicationFactor operation.
/// </summary>
public sealed record DecreaseReplicationFactorOperationRequest
{
    public required XAmzTargetDecreaseReplicationFactor XAmzTarget { get; init; }
}
