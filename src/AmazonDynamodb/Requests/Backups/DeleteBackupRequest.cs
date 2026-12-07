using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Backups;

/// <summary>
/// The inputs of the DeleteBackup operation.
/// </summary>
public sealed record DeleteBackupRequest
{
    public required XAmzTargetDeleteBackup XAmzTarget { get; init; }
}
