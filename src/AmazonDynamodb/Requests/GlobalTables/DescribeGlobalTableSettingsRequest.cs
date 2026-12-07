using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.GlobalTables;

/// <summary>
/// The inputs of the DescribeGlobalTableSettings operation.
/// </summary>
public sealed record DescribeGlobalTableSettingsRequest
{
    public required XAmzTargetDescribeGlobalTableSettings XAmzTarget { get; init; }
}
