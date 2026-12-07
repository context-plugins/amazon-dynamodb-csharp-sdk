using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Transactions;

/// <summary>
/// The inputs of the TransactWriteItems2 operation.
/// </summary>
public sealed record TransactWriteItems2Request
{
    public required XAmzTargetTransactWriteItems XAmzTarget { get; init; }
}
