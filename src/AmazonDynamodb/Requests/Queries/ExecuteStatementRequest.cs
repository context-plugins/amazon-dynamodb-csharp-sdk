using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Queries;

/// <summary>
/// The inputs of the ExecuteStatement operation.
/// </summary>
public sealed record ExecuteStatementRequest
{
    public required XAmzTargetAmazonDynamoDbQueriesApi XAmzTarget { get; init; }
}
