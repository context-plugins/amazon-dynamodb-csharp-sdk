using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ExportsImports;

/// <summary>
/// The inputs of the ExportTableToPointInTime operation.
/// </summary>
public sealed record ExportTableToPointInTimeRequest
{
    public required XAmzTargetAmazonDynamoDbExportsImportsApi XAmzTarget { get; init; }
}
