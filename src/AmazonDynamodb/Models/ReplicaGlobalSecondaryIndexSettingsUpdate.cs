using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record ReplicaGlobalSecondaryIndexSettingsUpdate
{
    /// <summary>
    /// The name of the global secondary index. The name must be unique among all other indexes on this table.
    /// </summary>
    [JsonPropertyName("IndexName")]
    public required string IndexName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of strongly consistent reads consumed per second before DynamoDB returns a ThrottlingException.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedReadCapacityUnits")]
    public int? ProvisionedReadCapacityUnits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedReadCapacityAutoScalingSettingsUpdate")]
    public AutoScalingSettingsUpdate? ProvisionedReadCapacityAutoScalingSettingsUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
