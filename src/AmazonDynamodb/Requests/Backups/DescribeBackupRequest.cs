using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Backups;

/// <summary>
/// The inputs of the DescribeBackup operation.
/// </summary>
public sealed record DescribeBackupRequest
{
    public required XAmzTargetDescribeBackup XAmzTarget { get; init; }
}
