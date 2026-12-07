using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Items;

/// <summary>
/// The inputs of the PutItem operation.
/// </summary>
public sealed record PutItemRequest
{
    public required XAmzTargetPutItem XAmzTarget { get; init; }
}
