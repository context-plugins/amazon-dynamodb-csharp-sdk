using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.BulkOperation;

/// <summary>
/// The inputs of the ListBulkOperations operation.
/// </summary>
public sealed record ListBulkOperationsRequest
{
    public required XAmzTargetListBulkOperations XAmzTarget { get; init; }
}
