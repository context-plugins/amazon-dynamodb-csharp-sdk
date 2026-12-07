using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tables;

/// <summary>
/// The inputs of the ImportTable2 operation.
/// </summary>
public sealed record ImportTable2Request
{
    public required XAmzTargetImportTable XAmzTarget { get; init; }
}
