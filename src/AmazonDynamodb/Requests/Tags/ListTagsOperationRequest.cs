using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tags;

/// <summary>
/// The inputs of the ListTags operation.
/// </summary>
public sealed record ListTagsOperationRequest
{
    public required XAmzTargetAmazonDynamoDbTagsApi XAmzTarget { get; init; }
}
