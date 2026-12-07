using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Operations;

/// <summary>
/// The inputs of the DescribeEvents operation.
/// </summary>
public sealed record DescribeEventsOperationRequest
{
    public required XAmzTargetDescribeEvents XAmzTarget { get; init; }
}
