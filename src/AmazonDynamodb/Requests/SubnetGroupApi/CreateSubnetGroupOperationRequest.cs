using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.SubnetGroupApi;

/// <summary>
/// The inputs of the CreateSubnetGroup operation.
/// </summary>
public sealed record CreateSubnetGroupOperationRequest
{
    public required XAmzTargetAmazonDynamoDbSubnetGroupApi XAmzTarget { get; init; }
}
