using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ExportsImports;

/// <summary>
/// The inputs of the DescribeExport operation.
/// </summary>
public sealed record DescribeExportRequest
{
    public required XAmzTargetDescribeExport XAmzTarget { get; init; }
}
