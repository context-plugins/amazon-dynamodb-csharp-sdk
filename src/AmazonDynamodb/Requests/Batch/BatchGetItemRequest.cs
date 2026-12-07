using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Batch;

/// <summary>
/// The inputs of the BatchGetItem operation.
/// </summary>
public sealed record BatchGetItemRequest
{
    public required XAmzTargetBatchGetItem XAmzTarget { get; init; }
}
