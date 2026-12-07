using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record ReplicaAutoScalingUpdate
{
    /// <summary>
    /// The Region where the replica exists.
    /// </summary>
    [JsonPropertyName("RegionName")]
    public required string RegionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Represents the auto scaling settings of global secondary indexes that will be modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaGlobalSecondaryIndexUpdates")]
    public IReadOnlyList<ReplicaGlobalSecondaryIndexAutoScalingUpdate>? ReplicaGlobalSecondaryIndexUpdates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaProvisionedReadCapacityAutoScalingUpdate")]
    public AutoScalingSettingsUpdate? ReplicaProvisionedReadCapacityAutoScalingUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicaAutoScalingUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegionName.ValueEquals(other.RegionName)
            && ReplicaGlobalSecondaryIndexUpdates.ValueEquals(other.ReplicaGlobalSecondaryIndexUpdates)
            && ReplicaProvisionedReadCapacityAutoScalingUpdate.ValueEquals(
                other.ReplicaProvisionedReadCapacityAutoScalingUpdate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegionName);
        hash.AddValue(ReplicaGlobalSecondaryIndexUpdates);
        hash.AddValue(ReplicaProvisionedReadCapacityAutoScalingUpdate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
