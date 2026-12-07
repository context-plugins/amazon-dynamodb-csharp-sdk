using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record ReplicaGlobalSecondaryIndexAutoScalingDescription
{
    /// <summary>
    /// The name of the global secondary index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexName")]
    public string? IndexName { get; init; }

    /// <summary>
    /// The current state of the replica global secondary index: CREATING - The index is being created. UPDATING - The table/index configuration is being updated. The table/index remains available for data operations when UPDATING DELETING - The index is being deleted. ACTIVE - The index is ready for use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexStatus")]
    public IndexStatusReplicaGlobalSecondaryIndexAutoScalingDescription? IndexStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedReadCapacityAutoScalingSettings")]
    public AutoScalingSettingsDescription? ProvisionedReadCapacityAutoScalingSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedWriteCapacityAutoScalingSettings")]
    public AutoScalingSettingsDescription? ProvisionedWriteCapacityAutoScalingSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
