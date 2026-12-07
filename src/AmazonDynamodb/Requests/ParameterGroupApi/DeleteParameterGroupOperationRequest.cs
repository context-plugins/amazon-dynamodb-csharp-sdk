using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ParameterGroupApi;

/// <summary>
/// The inputs of the DeleteParameterGroup operation.
/// </summary>
public sealed record DeleteParameterGroupOperationRequest
{
    public required XAmzTargetDeleteParameterGroup XAmzTarget { get; init; }
}
