using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Items;

/// <summary>
/// The inputs of the BatchGetItem2 operation.
/// </summary>
public sealed record BatchGetItem2Request
{
    public required XAmzTargetBatchGetItem XAmzTarget { get; init; }
}
