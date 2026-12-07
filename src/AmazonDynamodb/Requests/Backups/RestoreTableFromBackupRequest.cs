using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Backups;

/// <summary>
/// The inputs of the RestoreTableFromBackup operation.
/// </summary>
public sealed record RestoreTableFromBackupRequest
{
    public required XAmzTargetRestoreTableFromBackup XAmzTarget { get; init; }
}
