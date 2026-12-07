using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.StreamsKinesis;

/// <summary>
/// The inputs of the UpdateKinesisStreamingDestination operation.
/// </summary>
public sealed record UpdateKinesisStreamingDestinationRequest
{
    public required XAmzTargetUpdateKinesisStreamingDestination XAmzTarget { get; init; }
}
