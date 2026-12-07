using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.StreamsKinesis;

/// <summary>
/// The inputs of the EnableKinesisStreamingDestination operation.
/// </summary>
public sealed record EnableKinesisStreamingDestinationRequest
{
    public required XAmzTargetEnableKinesisStreamingDestination XAmzTarget { get; init; }
}
