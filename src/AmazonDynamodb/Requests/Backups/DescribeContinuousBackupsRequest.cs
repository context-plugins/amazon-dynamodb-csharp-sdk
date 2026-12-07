using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Backups;

/// <summary>
/// The inputs of the DescribeContinuousBackups operation.
/// </summary>
public sealed record DescribeContinuousBackupsRequest
{
    public required XAmzTargetDescribeContinuousBackups XAmzTarget { get; init; }
}
