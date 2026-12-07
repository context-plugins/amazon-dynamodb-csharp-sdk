using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tables;

/// <summary>
/// The inputs of the DeleteTable operation.
/// </summary>
public sealed record DeleteTableRequest
{
    public required XAmzTargetDeleteTable XAmzTarget { get; init; }
}
