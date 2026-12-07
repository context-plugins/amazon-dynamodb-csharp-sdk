using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Tables;

/// <summary>
/// The inputs of the ListTables operation.
/// </summary>
public sealed record ListTablesRequest
{
    public required XAmzTargetListTables XAmzTarget { get; init; }
}
