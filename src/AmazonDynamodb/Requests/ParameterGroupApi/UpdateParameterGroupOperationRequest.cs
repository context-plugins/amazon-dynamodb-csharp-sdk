using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Requests.ParameterGroupApi;

/// <summary>
/// The inputs of the UpdateParameterGroup operation.
/// </summary>
public sealed record UpdateParameterGroupOperationRequest
{
    public required XAmzTargetUpdateParameterGroup XAmzTarget { get; init; }
}
