using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tables;

/// <summary>
/// The inputs of the DescribeTable operation.
/// </summary>
public sealed record DescribeTableRequest
{
    public required XAmzTargetDescribeTable XAmzTarget { get; init; }
}
