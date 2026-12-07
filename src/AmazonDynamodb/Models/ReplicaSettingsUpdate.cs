using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record ReplicaSettingsUpdate
{
    /// <summary>
    /// The Region of the replica to be added.
    /// </summary>
    [JsonPropertyName("RegionName")]
    public required string RegionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of strongly consistent reads consumed per second before DynamoDB returns a ThrottlingException. For more information, see Specifying Read and Write Requirements in the Amazon DynamoDB Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaProvisionedReadCapacityUnits")]
    public int? ReplicaProvisionedReadCapacityUnits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaProvisionedReadCapacityAutoScalingSettingsUpdate")]
    public AutoScalingSettingsUpdate? ReplicaProvisionedReadCapacityAutoScalingSettingsUpdate { get; init; }

    /// <summary>
    /// Represents the settings of a global secondary index for a global table that will be modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaGlobalSecondaryIndexSettingsUpdate")]
    public IReadOnlyList<ReplicaGlobalSecondaryIndexSettingsUpdate>? ReplicaGlobalSecondaryIndexSettingsUpdate { get; init; }

    /// <summary>
    /// Replica-specific table class. If not specified, uses the source table's table class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaTableClass")]
    public ReplicaTableClass? ReplicaTableClass { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicaSettingsUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegionName.ValueEquals(other.RegionName)
            && ReplicaProvisionedReadCapacityUnits.ValueEquals(other.ReplicaProvisionedReadCapacityUnits)
            && ReplicaProvisionedReadCapacityAutoScalingSettingsUpdate.ValueEquals(
                other.ReplicaProvisionedReadCapacityAutoScalingSettingsUpdate)
            && ReplicaGlobalSecondaryIndexSettingsUpdate.ValueEquals(other.ReplicaGlobalSecondaryIndexSettingsUpdate)
            && ReplicaTableClass.ValueEquals(other.ReplicaTableClass)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegionName);
        hash.AddValue(ReplicaProvisionedReadCapacityUnits);
        hash.AddValue(ReplicaProvisionedReadCapacityAutoScalingSettingsUpdate);
        hash.AddValue(ReplicaGlobalSecondaryIndexSettingsUpdate);
        hash.AddValue(ReplicaTableClass);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
