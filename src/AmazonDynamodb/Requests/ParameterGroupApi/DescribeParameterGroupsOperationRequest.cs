using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ParameterGroupApi;

/// <summary>
/// The inputs of the DescribeParameterGroups operation.
/// </summary>
public sealed record DescribeParameterGroupsOperationRequest
{
    public required XAmzTargetDescribeParameterGroups XAmzTarget { get; init; }
}
