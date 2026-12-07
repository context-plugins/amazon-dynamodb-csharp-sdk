using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tables;

/// <summary>
/// The inputs of the CreateTable operation.
/// </summary>
public sealed record CreateTableRequest
{
    public required XAmzTargetAmazonDynamoDbTablesApi XAmzTarget { get; init; }
}
