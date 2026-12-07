using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Operations;

/// <summary>
/// The inputs of the DescribeStream operation.
/// </summary>
public sealed record DescribeStreamRequest
{
    public required XAmzTargetDescribeStream XAmzTarget { get; init; }
}
