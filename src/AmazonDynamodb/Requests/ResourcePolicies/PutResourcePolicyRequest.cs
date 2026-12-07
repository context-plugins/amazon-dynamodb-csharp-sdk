using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ResourcePolicies;

/// <summary>
/// The inputs of the PutResourcePolicy operation.
/// </summary>
public sealed record PutResourcePolicyRequest
{
    public required XAmzTargetPutResourcePolicy XAmzTarget { get; init; }
}
