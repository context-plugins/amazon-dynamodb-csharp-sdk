using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tables;

/// <summary>
/// The inputs of the ExportTableToPointInTime2 operation.
/// </summary>
public sealed record ExportTableToPointInTime2Request
{
    public required XAmzTargetExportTableToPointInTime XAmzTarget { get; init; }
}
