using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tables;

/// <summary>
/// The inputs of the RestoreTableToPointInTime2 operation.
/// </summary>
public sealed record RestoreTableToPointInTime2Request
{
    public required XAmzTargetRestoreTableToPointInTime XAmzTarget { get; init; }
}
