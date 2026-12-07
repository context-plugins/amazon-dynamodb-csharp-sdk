using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record ReplicaAutoScalingDescription
{
    /// <summary>
    /// The Region where the replica exists.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionName")]
    public string? RegionName { get; init; }

    /// <summary>
    /// Replica-specific global secondary index auto scaling settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalSecondaryIndexes")]
    public IReadOnlyList<ReplicaGlobalSecondaryIndexAutoScalingDescription>? GlobalSecondaryIndexes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaProvisionedReadCapacityAutoScalingSettings")]
    public AutoScalingSettingsDescription? ReplicaProvisionedReadCapacityAutoScalingSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaProvisionedWriteCapacityAutoScalingSettings")]
    public AutoScalingSettingsDescription? ReplicaProvisionedWriteCapacityAutoScalingSettings { get; init; }

    /// <summary>
    /// The current state of the replica: CREATING - The replica is being created. UPDATING - The replica is being updated. DELETING - The replica is being deleted. ACTIVE - The replica is ready for use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaStatus")]
    public ReplicaStatusReplicaAutoScalingDescription? ReplicaStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicaAutoScalingDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegionName.ValueEquals(other.RegionName)
            && GlobalSecondaryIndexes.ValueEquals(other.GlobalSecondaryIndexes)
            && ReplicaProvisionedReadCapacityAutoScalingSettings.ValueEquals(
                other.ReplicaProvisionedReadCapacityAutoScalingSettings)
            && ReplicaProvisionedWriteCapacityAutoScalingSettings.ValueEquals(
                other.ReplicaProvisionedWriteCapacityAutoScalingSettings)
            && ReplicaStatus.ValueEquals(other.ReplicaStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegionName);
        hash.AddValue(GlobalSecondaryIndexes);
        hash.AddValue(ReplicaProvisionedReadCapacityAutoScalingSettings);
        hash.AddValue(ReplicaProvisionedWriteCapacityAutoScalingSettings);
        hash.AddValue(ReplicaStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
