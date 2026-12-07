using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Operations;

/// <summary>
/// The inputs of the GetShardIterator operation.
/// </summary>
public sealed record GetShardIteratorRequest
{
    public required XAmzTargetGetShardIterator XAmzTarget { get; init; }
}
