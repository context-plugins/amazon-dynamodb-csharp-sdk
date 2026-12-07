using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsOfResource operation.
/// </summary>
public sealed record ListTagsOfResourceRequest
{
    public required XAmzTargetListTagsOfResource XAmzTarget { get; init; }
}
