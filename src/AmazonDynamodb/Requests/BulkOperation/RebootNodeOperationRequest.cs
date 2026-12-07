using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.BulkOperation;

/// <summary>
/// The inputs of the RebootNode operation.
/// </summary>
public sealed record RebootNodeOperationRequest
{
    public required XAmzTargetRebootNode XAmzTarget { get; init; }
}
