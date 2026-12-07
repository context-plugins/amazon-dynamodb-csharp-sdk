using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Operations;

/// <summary>
/// The inputs of the DescribeDefaultParameters operation.
/// </summary>
public sealed record DescribeDefaultParametersOperationRequest
{
    public required XAmzTargetDescribeDefaultParameters XAmzTarget { get; init; }
}
