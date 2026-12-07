using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Queries;

/// <summary>
/// The inputs of the Scan2 operation.
/// </summary>
public sealed record Scan2Request
{
    public required XAmzTargetScan XAmzTarget { get; init; }
}
