using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Backups;

/// <summary>
/// The inputs of the ListBackups operation.
/// </summary>
public sealed record ListBackupsRequest
{
    public required XAmzTargetListBackups XAmzTarget { get; init; }
}
