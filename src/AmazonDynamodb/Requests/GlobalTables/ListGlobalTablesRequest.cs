using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.GlobalTables;

/// <summary>
/// The inputs of the ListGlobalTables operation.
/// </summary>
public sealed record ListGlobalTablesRequest
{
    public required XAmzTargetListGlobalTables XAmzTarget { get; init; }
}
