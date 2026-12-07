using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Operations;

/// <summary>
/// The inputs of the RebootNode2 operation.
/// </summary>
public sealed record RebootNode2Request
{
    public required XAmzTargetRebootNode XAmzTarget { get; init; }
}
