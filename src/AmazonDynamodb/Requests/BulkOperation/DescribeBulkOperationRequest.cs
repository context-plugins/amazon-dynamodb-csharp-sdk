using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.BulkOperation;

/// <summary>
/// The inputs of the DescribeBulkOperation operation.
/// </summary>
public sealed record DescribeBulkOperationRequest
{
    public required XAmzTargetDescribeBulkOperation XAmzTarget { get; init; }
}
