using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Batch;

/// <summary>
/// The inputs of the BatchExecuteStatement operation.
/// </summary>
public sealed record BatchExecuteStatementRequest
{
    public required XAmzTargetAmazonDynamoDbBatchApi XAmzTarget { get; init; }
}
