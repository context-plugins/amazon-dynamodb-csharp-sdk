using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record ReplicaDescriptionAmazonDynamoDbTablesApi
{
    /// <summary>
    /// The name of the Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionName")]
    public string? RegionName { get; init; }

    /// <summary>
    /// The current state of the replica: CREATING - The replica is being created. UPDATING - The replica is being updated. DELETING - The replica is being deleted. ACTIVE - The replica is ready for use. REGION_DISABLED - The replica is inaccessible because the Amazon Web Services Region has been disabled. If the Amazon Web Services Region remains inaccessible for more than 20 hours, DynamoDB will remove this replica from the replication group. The replica will not be deleted and replication will stop from and to this region. INACCESSIBLE_ENCRYPTION_CREDENTIALS - The KMS key used to encrypt the table
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaStatus")]
    public ReplicaStatus? ReplicaStatus { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the global table replica.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaArn")]
    public string? ReplicaArn { get; init; }

    /// <summary>
    /// Detailed information about the replica status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaStatusDescription")]
    public string? ReplicaStatusDescription { get; init; }

    /// <summary>
    /// Specifies the progress of a Create, Update, or Delete action on the replica as a percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaStatusPercentProgress")]
    public string? ReplicaStatusPercentProgress { get; init; }

    /// <summary>
    /// The KMS key of the replica that will be used for KMS encryption.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KMSMasterKeyId")]
    public string? KmsMasterKeyId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedThroughputOverride")]
    public ProvisionedThroughputOverride? ProvisionedThroughputOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandThroughputOverride")]
    public OnDemandThroughputOverride? OnDemandThroughputOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmThroughput")]
    public TableWarmThroughputDescription? WarmThroughput { get; init; }

    /// <summary>
    /// Replica-specific global secondary index settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalSecondaryIndexes")]
    public IReadOnlyList<ReplicaGlobalSecondaryIndexDescription>? GlobalSecondaryIndexes { get; init; }

    /// <summary>
    /// The time at which the replica was first detected as inaccessible. To determine cause of inaccessibility check the ReplicaStatus property.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaInaccessibleDateTime")]
    public DateTimeOffset? ReplicaInaccessibleDateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaTableClassSummary")]
    public TableClassSummaryAmazonDynamoDbTablesApi? ReplicaTableClassSummary { get; init; }

    /// <summary>
    /// Indicates one of the settings synchronization modes for the global table replica: ENABLED: Indicates that the settings synchronization mode for the global table replica is enabled. DISABLED: Indicates that the settings synchronization mode for the global table replica is disabled. ENABLED_WITH_OVERRIDES: This mode is set by default for a same account global table. Indicates that certain global table settings can be overridden.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTableSettingsReplicationMode")]
    public GlobalTableSettingsReplicationModeReplicaDescription? GlobalTableSettingsReplicationMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicaDescriptionAmazonDynamoDbTablesApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegionName.ValueEquals(other.RegionName)
            && ReplicaStatus.ValueEquals(other.ReplicaStatus)
            && ReplicaArn.ValueEquals(other.ReplicaArn)
            && ReplicaStatusDescription.ValueEquals(other.ReplicaStatusDescription)
            && ReplicaStatusPercentProgress.ValueEquals(other.ReplicaStatusPercentProgress)
            && KmsMasterKeyId.ValueEquals(other.KmsMasterKeyId)
            && ProvisionedThroughputOverride.ValueEquals(other.ProvisionedThroughputOverride)
            && OnDemandThroughputOverride.ValueEquals(other.OnDemandThroughputOverride)
            && WarmThroughput.ValueEquals(other.WarmThroughput)
            && GlobalSecondaryIndexes.ValueEquals(other.GlobalSecondaryIndexes)
            && ReplicaInaccessibleDateTime.ValueEquals(other.ReplicaInaccessibleDateTime)
            && ReplicaTableClassSummary.ValueEquals(other.ReplicaTableClassSummary)
            && GlobalTableSettingsReplicationMode.ValueEquals(other.GlobalTableSettingsReplicationMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegionName);
        hash.AddValue(ReplicaStatus);
        hash.AddValue(ReplicaArn);
        hash.AddValue(ReplicaStatusDescription);
        hash.AddValue(ReplicaStatusPercentProgress);
        hash.AddValue(KmsMasterKeyId);
        hash.AddValue(ProvisionedThroughputOverride);
        hash.AddValue(OnDemandThroughputOverride);
        hash.AddValue(WarmThroughput);
        hash.AddValue(GlobalSecondaryIndexes);
        hash.AddValue(ReplicaInaccessibleDateTime);
        hash.AddValue(ReplicaTableClassSummary);
        hash.AddValue(GlobalTableSettingsReplicationMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
