using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record UpdateGlobalTableSettingsInput
{
    /// <summary>
    /// The name of the global table
    /// </summary>
    [JsonPropertyName("GlobalTableName")]
    public required string GlobalTableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The billing mode of the global table. If GlobalTableBillingMode is not specified, the global table defaults to PROVISIONED capacity billing mode. PROVISIONED - We recommend using PROVISIONED for predictable workloads. PROVISIONED sets the billing mode to Provisioned capacity mode. PAY_PER_REQUEST - We recommend using PAY_PER_REQUEST for unpredictable workloads. PAY_PER_REQUEST sets the billing mode to On-demand capacity mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTableBillingMode")]
    public GlobalTableBillingMode? GlobalTableBillingMode { get; init; }

    /// <summary>
    /// The maximum number of writes consumed per second before DynamoDB returns a ThrottlingException.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTableProvisionedWriteCapacityUnits")]
    public int? GlobalTableProvisionedWriteCapacityUnits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTableProvisionedWriteCapacityAutoScalingSettingsUpdate")]
    public AutoScalingSettingsUpdate? GlobalTableProvisionedWriteCapacityAutoScalingSettingsUpdate { get; init; }

    /// <summary>
    /// Represents the settings of a global secondary index for a global table that will be modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTableGlobalSecondaryIndexSettingsUpdate")]
    public IReadOnlyList<GlobalTableGlobalSecondaryIndexSettingsUpdate>? GlobalTableGlobalSecondaryIndexSettingsUpdate { get; init; }

    /// <summary>
    /// Represents the settings for a global table in a Region that will be modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaSettingsUpdate")]
    public IReadOnlyList<ReplicaSettingsUpdate>? ReplicaSettingsUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateGlobalTableSettingsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GlobalTableName.ValueEquals(other.GlobalTableName)
            && GlobalTableBillingMode.ValueEquals(other.GlobalTableBillingMode)
            && GlobalTableProvisionedWriteCapacityUnits.ValueEquals(other.GlobalTableProvisionedWriteCapacityUnits)
            && GlobalTableProvisionedWriteCapacityAutoScalingSettingsUpdate.ValueEquals(
                other.GlobalTableProvisionedWriteCapacityAutoScalingSettingsUpdate)
            && GlobalTableGlobalSecondaryIndexSettingsUpdate.ValueEquals(
                other.GlobalTableGlobalSecondaryIndexSettingsUpdate)
            && ReplicaSettingsUpdate.ValueEquals(other.ReplicaSettingsUpdate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GlobalTableName);
        hash.AddValue(GlobalTableBillingMode);
        hash.AddValue(GlobalTableProvisionedWriteCapacityUnits);
        hash.AddValue(GlobalTableProvisionedWriteCapacityAutoScalingSettingsUpdate);
        hash.AddValue(GlobalTableGlobalSecondaryIndexSettingsUpdate);
        hash.AddValue(ReplicaSettingsUpdate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
