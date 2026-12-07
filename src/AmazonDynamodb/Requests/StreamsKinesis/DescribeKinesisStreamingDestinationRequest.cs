using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.StreamsKinesis;

/// <summary>
/// The inputs of the DescribeKinesisStreamingDestination operation.
/// </summary>
public sealed record DescribeKinesisStreamingDestinationRequest
{
    public required XAmzTargetAmazonDynamoDbStreamsKinesisApi XAmzTarget { get; init; }
}
