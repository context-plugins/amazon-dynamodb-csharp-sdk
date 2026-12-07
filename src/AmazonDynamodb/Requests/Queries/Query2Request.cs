using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Queries;

/// <summary>
/// The inputs of the Query2 operation.
/// </summary>
public sealed record Query2Request
{
    public required XAmzTargetQuery XAmzTarget { get; init; }
}
