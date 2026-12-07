using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.BulkOperation;

/// <summary>
/// The inputs of the Query operation.
/// </summary>
public sealed record QueryRequest
{
    public required XAmzTargetQuery XAmzTarget { get; init; }
}
