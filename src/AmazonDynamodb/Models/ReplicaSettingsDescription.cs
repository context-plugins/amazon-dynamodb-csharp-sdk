using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record ReplicaSettingsDescription
{
    /// <summary>
    /// The Region name of the replica.
    /// </summary>
    [JsonPropertyName("RegionName")]
    public required string RegionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current state of the Region: CREATING - The Region is being created. UPDATING - The Region is being updated. DELETING - The Region is being deleted. ACTIVE - The Region is ready for use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaStatus")]
    public ReplicaStatusReplicaSettingsDescription? ReplicaStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaBillingModeSummary")]
    public BillingModeSummary? ReplicaBillingModeSummary { get; init; }

    /// <summary>
    /// The maximum number of strongly consistent reads consumed per second before DynamoDB returns a ThrottlingException. For more information, see Specifying Read and Write Requirements in the Amazon DynamoDB Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaProvisionedReadCapacityUnits")]
    public int? ReplicaProvisionedReadCapacityUnits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaProvisionedReadCapacityAutoScalingSettings")]
    public AutoScalingSettingsDescription? ReplicaProvisionedReadCapacityAutoScalingSettings { get; init; }

    /// <summary>
    /// The maximum number of writes consumed per second before DynamoDB returns a ThrottlingException. For more information, see Specifying Read and Write Requirements in the Amazon DynamoDB Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaProvisionedWriteCapacityUnits")]
    public int? ReplicaProvisionedWriteCapacityUnits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaProvisionedWriteCapacityAutoScalingSettings")]
    public AutoScalingSettingsDescription? ReplicaProvisionedWriteCapacityAutoScalingSettings { get; init; }

    /// <summary>
    /// Replica global secondary index settings for the global table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaGlobalSecondaryIndexSettings")]
    public IReadOnlyList<ReplicaGlobalSecondaryIndexSettingsDescription>? ReplicaGlobalSecondaryIndexSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaTableClassSummary")]
    public TableClassSummary? ReplicaTableClassSummary { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicaSettingsDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegionName.ValueEquals(other.RegionName)
            && ReplicaStatus.ValueEquals(other.ReplicaStatus)
            && ReplicaBillingModeSummary.ValueEquals(other.ReplicaBillingModeSummary)
            && ReplicaProvisionedReadCapacityUnits.ValueEquals(other.ReplicaProvisionedReadCapacityUnits)
            && ReplicaProvisionedReadCapacityAutoScalingSettings.ValueEquals(
                other.ReplicaProvisionedReadCapacityAutoScalingSettings)
            && ReplicaProvisionedWriteCapacityUnits.ValueEquals(other.ReplicaProvisionedWriteCapacityUnits)
            && ReplicaProvisionedWriteCapacityAutoScalingSettings.ValueEquals(
                other.ReplicaProvisionedWriteCapacityAutoScalingSettings)
            && ReplicaGlobalSecondaryIndexSettings.ValueEquals(other.ReplicaGlobalSecondaryIndexSettings)
            && ReplicaTableClassSummary.ValueEquals(other.ReplicaTableClassSummary)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegionName);
        hash.AddValue(ReplicaStatus);
        hash.AddValue(ReplicaBillingModeSummary);
        hash.AddValue(ReplicaProvisionedReadCapacityUnits);
        hash.AddValue(ReplicaProvisionedReadCapacityAutoScalingSettings);
        hash.AddValue(ReplicaProvisionedWriteCapacityUnits);
        hash.AddValue(ReplicaProvisionedWriteCapacityAutoScalingSettings);
        hash.AddValue(ReplicaGlobalSecondaryIndexSettings);
        hash.AddValue(ReplicaTableClassSummary);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
