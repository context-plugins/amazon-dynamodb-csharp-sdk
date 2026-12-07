using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Backups;

/// <summary>
/// The inputs of the CreateBackup operation.
/// </summary>
public sealed record CreateBackupRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
