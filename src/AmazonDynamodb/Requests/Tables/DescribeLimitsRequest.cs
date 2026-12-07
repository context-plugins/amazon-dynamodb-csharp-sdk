using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tables;

/// <summary>
/// The inputs of the DescribeLimits operation.
/// </summary>
public sealed record DescribeLimitsRequest
{
    public required XAmzTargetDescribeLimits XAmzTarget { get; init; }
}
