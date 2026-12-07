using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record RestoreTableToPointInTimeInput
{
    /// <summary>
    /// The DynamoDB table that will be restored. This value is an Amazon Resource Name (ARN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceTableArn")]
    public string? SourceTableArn { get; init; }

    /// <summary>
    /// Name of the source table that is being restored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceTableName")]
    public string? SourceTableName { get; init; }

    /// <summary>
    /// The name of the new table to which it must be restored to.
    /// </summary>
    [JsonPropertyName("TargetTableName")]
    public required string TargetTableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Restore the table to the latest possible time. LatestRestorableDateTime is typically 5 minutes before the current time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseLatestRestorableTime")]
    public bool? UseLatestRestorableTime { get; init; }

    /// <summary>
    /// Time in the past to restore the table to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RestoreDateTime")]
    public DateTimeOffset? RestoreDateTime { get; init; }

    /// <summary>
    /// The billing mode of the restored table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingModeOverride")]
    public BillingModeOverride? BillingModeOverride { get; init; }

    /// <summary>
    /// List of global secondary indexes for the restored table. The indexes provided should match existing secondary indexes. You can choose to exclude some or all of the indexes at the time of restore. The WarmThroughput setting is not supported on global secondary indexes when you use RestoreTableToPointInTime. Although WarmThroughput appears in the shared index definition, including it in a GlobalSecondaryIndexOverride entry causes the request to fail with a validation error.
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
    /// The vector indexes for the restored table. If not specified, all vector indexes from the source table are restored. The indexes provided must match existing vector indexes from the source table. You can choose to exclude some or all of the vector indexes at the time of restore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VectorIndexOverride")]
    public IReadOnlyList<VectorIndex>? VectorIndexOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RestoreTableToPointInTimeInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceTableArn.ValueEquals(other.SourceTableArn)
            && SourceTableName.ValueEquals(other.SourceTableName)
            && TargetTableName.ValueEquals(other.TargetTableName)
            && UseLatestRestorableTime.ValueEquals(other.UseLatestRestorableTime)
            && RestoreDateTime.ValueEquals(other.RestoreDateTime)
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
        hash.AddValue(SourceTableArn);
        hash.AddValue(SourceTableName);
        hash.AddValue(TargetTableName);
        hash.AddValue(UseLatestRestorableTime);
        hash.AddValue(RestoreDateTime);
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
