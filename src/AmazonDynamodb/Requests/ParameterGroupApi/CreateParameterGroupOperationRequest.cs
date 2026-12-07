using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ParameterGroupApi;

/// <summary>
/// The inputs of the CreateParameterGroup operation.
/// </summary>
public sealed record CreateParameterGroupOperationRequest
{
    public required XAmzTargetAmazonDynamoDbParameterGroupApi XAmzTarget { get; init; }
}
