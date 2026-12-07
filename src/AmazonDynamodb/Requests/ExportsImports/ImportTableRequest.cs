using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ExportsImports;

/// <summary>
/// The inputs of the ImportTable operation.
/// </summary>
public sealed record ImportTableRequest
{
    public required XAmzTargetImportTable XAmzTarget { get; init; }
}
