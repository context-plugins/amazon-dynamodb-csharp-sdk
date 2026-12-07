using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record ReplicaGlobalSecondaryIndexSettingsDescription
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
    /// The current status of the global secondary index: CREATING - The global secondary index is being created. UPDATING - The global secondary index is being updated. DELETING - The global secondary index is being deleted. ACTIVE - The global secondary index is ready for use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexStatus")]
    public IndexStatusAmazonDynamoDbGlobalTablesApi? IndexStatus { get; init; }

    /// <summary>
    /// The maximum number of strongly consistent reads consumed per second before DynamoDB returns a ThrottlingException.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedReadCapacityUnits")]
    public int? ProvisionedReadCapacityUnits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedReadCapacityAutoScalingSettings")]
    public AutoScalingSettingsDescription? ProvisionedReadCapacityAutoScalingSettings { get; init; }

    /// <summary>
    /// The maximum number of writes consumed per second before DynamoDB returns a ThrottlingException.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedWriteCapacityUnits")]
    public int? ProvisionedWriteCapacityUnits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedWriteCapacityAutoScalingSettings")]
    public AutoScalingSettingsDescription? ProvisionedWriteCapacityAutoScalingSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
