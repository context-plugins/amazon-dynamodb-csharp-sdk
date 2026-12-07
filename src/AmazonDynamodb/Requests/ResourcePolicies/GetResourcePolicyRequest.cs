using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ResourcePolicies;

/// <summary>
/// The inputs of the GetResourcePolicy operation.
/// </summary>
public sealed record GetResourcePolicyRequest
{
    public required XAmzTargetGetResourcePolicy XAmzTarget { get; init; }
}
