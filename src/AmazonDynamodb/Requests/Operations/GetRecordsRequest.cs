using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Operations;

/// <summary>
/// The inputs of the GetRecords operation.
/// </summary>
public sealed record GetRecordsRequest
{
    public required XAmzTargetGetRecords XAmzTarget { get; init; }
}
