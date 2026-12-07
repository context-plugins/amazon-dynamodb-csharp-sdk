using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Operations;

/// <summary>
/// The inputs of the StartBulkPutItems operation.
/// </summary>
public sealed record StartBulkPutItemsRequest
{
    public required XAmzTargetStartBulkPutItems XAmzTarget { get; init; }
}
