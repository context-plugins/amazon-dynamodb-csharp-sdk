using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.GlobalTables;

/// <summary>
/// The inputs of the DescribeGlobalTable operation.
/// </summary>
public sealed record DescribeGlobalTableRequest
{
    public required XAmzTargetDescribeGlobalTable XAmzTarget { get; init; }
}
