using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.StreamsKinesis;

/// <summary>
/// The inputs of the DisableKinesisStreamingDestination operation.
/// </summary>
public sealed record DisableKinesisStreamingDestinationRequest
{
    public required XAmzTargetDisableKinesisStreamingDestination XAmzTarget { get; init; }
}
