using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tables;

/// <summary>
/// The inputs of the RestoreTableFromBackup2 operation.
/// </summary>
public sealed record RestoreTableFromBackup2Request
{
    public required XAmzTargetRestoreTableFromBackup XAmzTarget { get; init; }
}
