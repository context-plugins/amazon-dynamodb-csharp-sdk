using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.BulkOperation;

/// <summary>
/// The inputs of the IncreaseReplicationFactor operation.
/// </summary>
public sealed record IncreaseReplicationFactorOperationRequest
{
    public required XAmzTargetIncreaseReplicationFactor XAmzTarget { get; init; }
}
