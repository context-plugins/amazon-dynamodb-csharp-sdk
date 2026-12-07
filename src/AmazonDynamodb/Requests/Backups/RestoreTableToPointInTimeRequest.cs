using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Backups;

/// <summary>
/// The inputs of the RestoreTableToPointInTime operation.
/// </summary>
public sealed record RestoreTableToPointInTimeRequest
{
    public required XAmzTargetRestoreTableToPointInTime XAmzTarget { get; init; }
}
