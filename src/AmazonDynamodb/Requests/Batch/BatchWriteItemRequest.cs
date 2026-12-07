using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Batch;

/// <summary>
/// The inputs of the BatchWriteItem operation.
/// </summary>
public sealed record BatchWriteItemRequest
{
    public required XAmzTargetBatchWriteItem XAmzTarget { get; init; }
}
