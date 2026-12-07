using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Ttl;

/// <summary>
/// The inputs of the DescribeTimeToLive operation.
/// </summary>
public sealed record DescribeTimeToLiveRequest
{
    public required XAmzTargetAmazonDynamoDbTtlApi XAmzTarget { get; init; }
}
