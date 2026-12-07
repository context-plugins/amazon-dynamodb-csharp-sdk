using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.BulkOperation;

/// <summary>
/// The inputs of the CancelBulkOperation operation.
/// </summary>
public sealed record CancelBulkOperationRequest
{
    public required XAmzTargetAmazonDynamoDbBulkOperationApi XAmzTarget { get; init; }
}
