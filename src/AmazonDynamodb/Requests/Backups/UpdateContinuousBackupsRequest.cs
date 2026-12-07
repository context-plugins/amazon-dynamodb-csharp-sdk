using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Backups;

/// <summary>
/// The inputs of the UpdateContinuousBackups operation.
/// </summary>
public sealed record UpdateContinuousBackupsRequest
{
    public required XAmzTargetUpdateContinuousBackups XAmzTarget { get; init; }
}
