using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record UpdateTableInput
{
    /// <summary>
    /// An array of attributes that describe the key schema for the table and indexes. If you are adding a new global secondary index to the table, AttributeDefinitions must include the key element(s) of the new index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeDefinitions")]
    public IReadOnlyList<AttributeDefinition>? AttributeDefinitions { get; init; }

    /// <summary>
    /// The name of the table to be updated. You can also provide the Amazon Resource Name (ARN) of the table in this parameter.
    /// </summary>
    [JsonPropertyName("TableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Controls how you are charged for read and write throughput and how you manage capacity. When switching from pay-per-request to provisioned capacity, initial provisioned capacity values must be set. The initial provisioned capacity values are estimated based on the consumed read and write capacity of your table and global secondary indexes over the past 30 minutes. PAY_PER_REQUEST - We recommend using PAY_PER_REQUEST for most DynamoDB workloads. PAY_PER_REQUEST sets the billing mode to On-demand capacity mode. PROVISIONED - We recommend using PROVISIONED for steady workloads with predictable gr
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingMode")]
    public BillingModeUpdateTableInput? BillingMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedThroughput")]
    public ProvisionedThroughput? ProvisionedThroughput { get; init; }

    /// <summary>
    /// An array of one or more global secondary indexes for the table. For each index in the array, you can request one action: Create - add a new global secondary index to the table. Update - modify the provisioned throughput settings of an existing global secondary index. Delete - remove a global secondary index from the table. You can create or delete only one global secondary index per UpdateTable operation. For more information, see Managing Global Secondary Indexes in the Amazon DynamoDB Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalSecondaryIndexUpdates")]
    public IReadOnlyList<GlobalSecondaryIndexUpdate>? GlobalSecondaryIndexUpdates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamSpecification")]
    public StreamSpecification? StreamSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SSESpecification")]
    public SseSpecification? SseSpecification { get; init; }

    /// <summary>
    /// A list of replica update actions (create, delete, update, or disassociate) for the table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaUpdates")]
    public IReadOnlyList<ReplicationGroupUpdate>? ReplicaUpdates { get; init; }

    /// <summary>
    /// The table class of the table to be updated. Valid values are STANDARD and STANDARD_INFREQUENT_ACCESS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableClass")]
    public TableClassUpdateTableInput? TableClass { get; init; }

    /// <summary>
    /// Indicates whether deletion protection is to be enabled (true) or disabled (false) on the table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtectionEnabled")]
    public bool? DeletionProtectionEnabled { get; init; }

    /// <summary>
    /// Specifies the consistency mode for a new global table. This parameter is only valid when you create a global table by specifying one or more Create actions in the ReplicaUpdates action list. You can specify one of the following consistency modes: EVENTUAL: Configures a new global table for multi-Region eventual consistency (MREC). This is the default consistency mode for global tables. STRONG: Configures a new global table for multi-Region strong consistency (MRSC). If you don't specify this field, the global table consistency mode defaults to EVENTUAL. For more information about global tables
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiRegionConsistency")]
    public MultiRegionConsistencyUpdateTableInput? MultiRegionConsistency { get; init; }

    /// <summary>
    /// A list of witness updates for a MRSC global table. A witness provides a cost-effective alternative to a full replica in a MRSC global table by maintaining replicated change data written to global table replicas. You cannot perform read or write operations on a witness. For each witness, you can request one action: Create - add a new witness to the global table. Delete - remove a witness from the global table. You can create or delete only one witness per UpdateTable operation. For more information, see Multi-Region strong consistency (MRSC) in the Amazon DynamoDB Developer Guide
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTableWitnessUpdates")]
    public IReadOnlyList<GlobalTableWitnessGroupUpdate>? GlobalTableWitnessUpdates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandThroughput")]
    public OnDemandThroughput? OnDemandThroughput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmThroughput")]
    public WarmThroughput? WarmThroughput { get; init; }

    /// <summary>
    /// Controls the settings replication mode for a global table replica. This attribute can be defined using UpdateTable operation only on a regional table with values: ENABLED: Defines settings replication on a regional table to be used as a source table for creating Multi-Account Global Table. DISABLED: Remove settings replication on a regional table. Settings replication needs to be defined to ENABLED again in order to create a Multi-Account Global Table using this table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTableSettingsReplicationMode")]
    public GlobalTableSettingsReplicationModeUpdateTableInput? GlobalTableSettingsReplicationMode { get; init; }

    /// <summary>
    /// Specifies whether disassociation protection is enabled (true) or disabled (false) for the local replica of a multi-Region eventual consistency (MREC) global table using Version 2019.11.21. Disassociation protection is enabled by default. If you omit this parameter, the existing setting is unchanged. This setting is independent of DeletionProtectionEnabled. You can't combine this change with any other change in the same UpdateTable request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisassociationProtectionEnabled")]
    public bool? DisassociationProtectionEnabled { get; init; }

    /// <summary>
    /// A list of vector indexes to be added to or removed from the table. You can add or remove one vector index for each UpdateTable operation. To add a vector index, specify IndexName, VectorAttribute, Dimensions, DistanceFunction, and Projection. To remove a vector index, specify only the IndexName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VectorIndexUpdates")]
    public IReadOnlyList<VectorIndexUpdate>? VectorIndexUpdates { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateTableInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttributeDefinitions.ValueEquals(other.AttributeDefinitions)
            && TableName.ValueEquals(other.TableName)
            && BillingMode.ValueEquals(other.BillingMode)
            && ProvisionedThroughput.ValueEquals(other.ProvisionedThroughput)
            && GlobalSecondaryIndexUpdates.ValueEquals(other.GlobalSecondaryIndexUpdates)
            && StreamSpecification.ValueEquals(other.StreamSpecification)
            && SseSpecification.ValueEquals(other.SseSpecification)
            && ReplicaUpdates.ValueEquals(other.ReplicaUpdates)
            && TableClass.ValueEquals(other.TableClass)
            && DeletionProtectionEnabled.ValueEquals(other.DeletionProtectionEnabled)
            && MultiRegionConsistency.ValueEquals(other.MultiRegionConsistency)
            && GlobalTableWitnessUpdates.ValueEquals(other.GlobalTableWitnessUpdates)
            && OnDemandThroughput.ValueEquals(other.OnDemandThroughput)
            && WarmThroughput.ValueEquals(other.WarmThroughput)
            && GlobalTableSettingsReplicationMode.ValueEquals(other.GlobalTableSettingsReplicationMode)
            && DisassociationProtectionEnabled.ValueEquals(other.DisassociationProtectionEnabled)
            && VectorIndexUpdates.ValueEquals(other.VectorIndexUpdates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttributeDefinitions);
        hash.AddValue(TableName);
        hash.AddValue(BillingMode);
        hash.AddValue(ProvisionedThroughput);
        hash.AddValue(GlobalSecondaryIndexUpdates);
        hash.AddValue(StreamSpecification);
        hash.AddValue(SseSpecification);
        hash.AddValue(ReplicaUpdates);
        hash.AddValue(TableClass);
        hash.AddValue(DeletionProtectionEnabled);
        hash.AddValue(MultiRegionConsistency);
        hash.AddValue(GlobalTableWitnessUpdates);
        hash.AddValue(OnDemandThroughput);
        hash.AddValue(WarmThroughput);
        hash.AddValue(GlobalTableSettingsReplicationMode);
        hash.AddValue(DisassociationProtectionEnabled);
        hash.AddValue(VectorIndexUpdates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
