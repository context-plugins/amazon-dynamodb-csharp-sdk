using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ClusterApi;

/// <summary>
/// The inputs of the CreateCluster operation.
/// </summary>
public sealed record CreateClusterOperationRequest
{
    public required XAmzTargetAmazonDynamoDbClusterApi XAmzTarget { get; init; }
}
