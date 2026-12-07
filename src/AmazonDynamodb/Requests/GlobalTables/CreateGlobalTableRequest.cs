using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.GlobalTables;

/// <summary>
/// The inputs of the CreateGlobalTable operation.
/// </summary>
public sealed record CreateGlobalTableRequest
{
    public required XAmzTargetAmazonDynamoDbGlobalTablesApi XAmzTarget { get; init; }
}
