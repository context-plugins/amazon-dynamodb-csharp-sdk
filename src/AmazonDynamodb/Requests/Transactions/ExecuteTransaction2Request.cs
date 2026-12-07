using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Transactions;

/// <summary>
/// The inputs of the ExecuteTransaction2 operation.
/// </summary>
public sealed record ExecuteTransaction2Request
{
    public required XAmzTargetExecuteTransaction XAmzTarget { get; init; }
}
