using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record RestoreTableFromBackupInput
{
    /// <summary>
    /// The name of the new table to which the backup must be restored.
    /// </summary>
    [JsonPropertyName("TargetTableName")]
    public required string TargetTableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the backup.
    /// </summary>
    [JsonPropertyName("BackupArn")]
    public required string BackupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The billing mode of the restored table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingModeOverride")]
    public BillingModeOverride? BillingModeOverride { get; init; }

    /// <summary>
    /// List of global secondary indexes for the restored table. The indexes provided should match existing secondary indexes. You can choose to exclude some or all of the indexes at the time of restore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalSecondaryIndexOverride")]
    public IReadOnlyList<GlobalSecondaryIndex>? GlobalSecondaryIndexOverride { get; init; }

    /// <summary>
    /// List of local secondary indexes for the restored table. The indexes provided should match existing secondary indexes. You can choose to exclude some or all of the indexes at the time of restore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalSecondaryIndexOverride")]
    public IReadOnlyList<LocalSecondaryIndex>? LocalSecondaryIndexOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedThroughputOverride")]
    public ProvisionedThroughput? ProvisionedThroughputOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandThroughputOverride")]
    public OnDemandThroughput? OnDemandThroughputOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SSESpecificationOverride")]
    public SseSpecification? SseSpecificationOverride { get; init; }

    /// <summary>
    /// The vector indexes for the restored table. If not specified, all vector indexes from the backup are restored. The indexes provided must match existing vector indexes from the backup. You can choose to exclude some or all of the vector indexes at the time of restore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VectorIndexOverride")]
    public IReadOnlyList<VectorIndex>? VectorIndexOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RestoreTableFromBackupInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetTableName.ValueEquals(other.TargetTableName)
            && BackupArn.ValueEquals(other.BackupArn)
            && BillingModeOverride.ValueEquals(other.BillingModeOverride)
            && GlobalSecondaryIndexOverride.ValueEquals(other.GlobalSecondaryIndexOverride)
            && LocalSecondaryIndexOverride.ValueEquals(other.LocalSecondaryIndexOverride)
            && ProvisionedThroughputOverride.ValueEquals(other.ProvisionedThroughputOverride)
            && OnDemandThroughputOverride.ValueEquals(other.OnDemandThroughputOverride)
            && SseSpecificationOverride.ValueEquals(other.SseSpecificationOverride)
            && VectorIndexOverride.ValueEquals(other.VectorIndexOverride)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetTableName);
        hash.AddValue(BackupArn);
        hash.AddValue(BillingModeOverride);
        hash.AddValue(GlobalSecondaryIndexOverride);
        hash.AddValue(LocalSecondaryIndexOverride);
        hash.AddValue(ProvisionedThroughputOverride);
        hash.AddValue(OnDemandThroughputOverride);
        hash.AddValue(SseSpecificationOverride);
        hash.AddValue(VectorIndexOverride);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
