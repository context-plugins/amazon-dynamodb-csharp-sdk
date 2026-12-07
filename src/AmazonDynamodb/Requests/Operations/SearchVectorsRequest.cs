using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.Operations;

/// <summary>
/// The inputs of the SearchVectors operation.
/// </summary>
public sealed record SearchVectorsRequest
{
    public required XAmzTargetSearchVectors XAmzTarget { get; init; }
}
