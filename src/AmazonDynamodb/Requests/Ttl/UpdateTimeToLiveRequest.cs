using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Ttl;

/// <summary>
/// The inputs of the UpdateTimeToLive operation.
/// </summary>
public sealed record UpdateTimeToLiveRequest
{
    public required XAmzTargetUpdateTimeToLive XAmzTarget { get; init; }
}
