using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.GlobalTables;

/// <summary>
/// The inputs of the UpdateGlobalTable operation.
/// </summary>
public sealed record UpdateGlobalTableRequest
{
    public required XAmzTargetUpdateGlobalTable XAmzTarget { get; init; }
}
