using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.SubnetGroupApi;

/// <summary>
/// The inputs of the DeleteSubnetGroup operation.
/// </summary>
public sealed record DeleteSubnetGroupOperationRequest
{
    public required XAmzTargetDeleteSubnetGroup XAmzTarget { get; init; }
}
