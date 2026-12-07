using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Items;

/// <summary>
/// The inputs of the UpdateItem operation.
/// </summary>
public sealed record UpdateItemRequest
{
    public required XAmzTargetUpdateItem XAmzTarget { get; init; }
}
