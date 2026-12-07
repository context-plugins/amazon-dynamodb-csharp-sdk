using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.GlobalTables;

/// <summary>
/// The inputs of the UpdateGlobalTableSettings operation.
/// </summary>
public sealed record UpdateGlobalTableSettingsRequest
{
    public required XAmzTargetUpdateGlobalTableSettings XAmzTarget { get; init; }
}
