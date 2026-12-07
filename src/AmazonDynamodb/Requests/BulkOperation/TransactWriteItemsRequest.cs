using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.BulkOperation;

/// <summary>
/// The inputs of the TransactWriteItems operation.
/// </summary>
public sealed record TransactWriteItemsRequest
{
    public required XAmzTargetTransactWriteItems XAmzTarget { get; init; }
}
