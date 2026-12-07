using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Items;

/// <summary>
/// The inputs of the GetItem operation.
/// </summary>
public sealed record GetItemRequest
{
    public required XAmzTargetGetItem XAmzTarget { get; init; }
}
