using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ExportsImports;

/// <summary>
/// The inputs of the ListExports operation.
/// </summary>
public sealed record ListExportsRequest
{
    public required XAmzTargetListExports XAmzTarget { get; init; }
}
