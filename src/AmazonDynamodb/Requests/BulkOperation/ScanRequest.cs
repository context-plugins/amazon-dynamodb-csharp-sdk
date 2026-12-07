using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.BulkOperation;

/// <summary>
/// The inputs of the Scan operation.
/// </summary>
public sealed record ScanRequest
{
    public required XAmzTargetScan XAmzTarget { get; init; }
}
