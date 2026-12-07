using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Items;

/// <summary>
/// The inputs of the DeleteItem operation.
/// </summary>
public sealed record DeleteItemRequest
{
    public required XAmzTargetDeleteItem XAmzTarget { get; init; }
}
