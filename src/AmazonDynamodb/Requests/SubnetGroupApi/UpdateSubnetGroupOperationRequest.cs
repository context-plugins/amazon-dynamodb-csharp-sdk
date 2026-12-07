using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.SubnetGroupApi;

/// <summary>
/// The inputs of the UpdateSubnetGroup operation.
/// </summary>
public sealed record UpdateSubnetGroupOperationRequest
{
    public required XAmzTargetUpdateSubnetGroup XAmzTarget { get; init; }
}
