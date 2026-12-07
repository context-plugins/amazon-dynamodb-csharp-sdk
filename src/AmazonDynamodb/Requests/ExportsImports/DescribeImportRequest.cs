using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ExportsImports;

/// <summary>
/// The inputs of the DescribeImport operation.
/// </summary>
public sealed record DescribeImportRequest
{
    public required XAmzTargetDescribeImport XAmzTarget { get; init; }
}
