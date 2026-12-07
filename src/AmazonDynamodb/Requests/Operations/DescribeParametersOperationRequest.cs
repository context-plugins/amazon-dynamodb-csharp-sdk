using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Operations;

/// <summary>
/// The inputs of the DescribeParameters operation.
/// </summary>
public sealed record DescribeParametersOperationRequest
{
    public required XAmzTargetDescribeParameters XAmzTarget { get; init; }
}
