using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Operations;

/// <summary>
/// The inputs of the ListStreams operation.
/// </summary>
public sealed record ListStreamsRequest
{
    public required XAmzTargetListStreams XAmzTarget { get; init; }
}
