using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record UpdateTableReplicaAutoScalingInput
{
    /// <summary>
    /// Represents the auto scaling settings of the global secondary indexes of the replica to be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalSecondaryIndexUpdates")]
    public IReadOnlyList<GlobalSecondaryIndexAutoScalingUpdate>? GlobalSecondaryIndexUpdates { get; init; }

    /// <summary>
    /// The name of the global table to be updated. You can also provide the Amazon Resource Name (ARN) of the table in this parameter.
    /// </summary>
    [JsonPropertyName("TableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedWriteCapacityAutoScalingUpdate")]
    public AutoScalingSettingsUpdate? ProvisionedWriteCapacityAutoScalingUpdate { get; init; }

    /// <summary>
    /// Represents the auto scaling settings of replicas of the table that will be modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaUpdates")]
    public IReadOnlyList<ReplicaAutoScalingUpdate>? ReplicaUpdates { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateTableReplicaAutoScalingInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GlobalSecondaryIndexUpdates.ValueEquals(other.GlobalSecondaryIndexUpdates)
            && TableName.ValueEquals(other.TableName)
            && ProvisionedWriteCapacityAutoScalingUpdate.ValueEquals(other.ProvisionedWriteCapacityAutoScalingUpdate)
            && ReplicaUpdates.ValueEquals(other.ReplicaUpdates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GlobalSecondaryIndexUpdates);
        hash.AddValue(TableName);
        hash.AddValue(ProvisionedWriteCapacityAutoScalingUpdate);
        hash.AddValue(ReplicaUpdates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
