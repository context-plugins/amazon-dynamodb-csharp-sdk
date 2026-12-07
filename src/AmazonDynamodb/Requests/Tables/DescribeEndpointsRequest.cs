using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tables;

/// <summary>
/// The inputs of the DescribeEndpoints operation.
/// </summary>
public sealed record DescribeEndpointsRequest
{
    public required XAmzTargetDescribeEndpoints XAmzTarget { get; init; }
}
