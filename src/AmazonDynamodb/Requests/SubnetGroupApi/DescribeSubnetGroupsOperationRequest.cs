using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.SubnetGroupApi;

/// <summary>
/// The inputs of the DescribeSubnetGroups operation.
/// </summary>
public sealed record DescribeSubnetGroupsOperationRequest
{
    public required XAmzTargetDescribeSubnetGroups XAmzTarget { get; init; }
}
