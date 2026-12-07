using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tags;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    public required XAmzTargetTagResource XAmzTarget { get; init; }
}
