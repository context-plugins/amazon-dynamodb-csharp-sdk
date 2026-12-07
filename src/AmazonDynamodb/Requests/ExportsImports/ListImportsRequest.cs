using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ExportsImports;

/// <summary>
/// The inputs of the ListImports operation.
/// </summary>
public sealed record ListImportsRequest
{
    public required XAmzTargetListImports XAmzTarget { get; init; }
}
