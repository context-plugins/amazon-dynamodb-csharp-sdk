using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ClusterApi;

/// <summary>
/// The inputs of the DescribeClusters operation.
/// </summary>
public sealed record DescribeClustersOperationRequest
{
    public required XAmzTargetDescribeClusters XAmzTarget { get; init; }
}
