using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record GlobalTableGlobalSecondaryIndexSettingsUpdate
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
    /// The maximum number of writes consumed per second before DynamoDB returns a ThrottlingException.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedWriteCapacityUnits")]
    public int? ProvisionedWriteCapacityUnits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedWriteCapacityAutoScalingSettingsUpdate")]
    public AutoScalingSettingsUpdate? ProvisionedWriteCapacityAutoScalingSettingsUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
