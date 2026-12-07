using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.BulkOperation;

/// <summary>
/// The inputs of the TransactGetItems operation.
/// </summary>
public sealed record TransactGetItemsRequest
{
    public required XAmzTargetTransactGetItems XAmzTarget { get; init; }
}
