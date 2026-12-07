using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tables;

/// <summary>
/// The inputs of the UpdateTable operation.
/// </summary>
public sealed record UpdateTableRequest
{
    public required XAmzTargetUpdateTable XAmzTarget { get; init; }
}
