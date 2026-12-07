using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Transactions;

/// <summary>
/// The inputs of the TransactGetItems2 operation.
/// </summary>
public sealed record TransactGetItems2Request
{
    public required XAmzTargetTransactGetItems XAmzTarget { get; init; }
}
