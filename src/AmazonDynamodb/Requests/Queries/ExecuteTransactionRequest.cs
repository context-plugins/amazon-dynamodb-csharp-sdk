using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Queries;

/// <summary>
/// The inputs of the ExecuteTransaction operation.
/// </summary>
public sealed record ExecuteTransactionRequest
{
    public required XAmzTargetExecuteTransaction XAmzTarget { get; init; }
}
