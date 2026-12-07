using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record ThrottlingReason
{
    /// <summary>
    /// The reason for throttling. The throttling reason follows a specific format: ResourceType+OperationType+LimitType: Resource Type (What is being throttled): Table or Index Operation Type (What kind of operation): Read or Write Limit Type (Why the throttling occurred): ProvisionedThroughputExceeded: The request rate is exceeding the provisioned throughput capacity (read or write capacity units) configured for a table or a global secondary index (GSI) in provisioned capacity mode. AccountLimitExceeded: The request rate has caused a table or global secondary index (GSI) in on-demand mode to exceed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the DynamoDB table or index that experienced the throttling event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resource")]
    public string? Resource { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
