using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ResourcePolicies;

/// <summary>
/// The inputs of the DeleteResourcePolicy operation.
/// </summary>
public sealed record DeleteResourcePolicyRequest
{
    public required XAmzTargetAmazonDynamoDbResourcePoliciesApi XAmzTarget { get; init; }
}
