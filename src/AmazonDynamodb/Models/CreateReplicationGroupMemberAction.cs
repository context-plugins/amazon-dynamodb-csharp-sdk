using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record CreateReplicationGroupMemberAction
{
    /// <summary>
    /// The Region where the new replica will be created.
    /// </summary>
    [JsonPropertyName("RegionName")]
    public required string RegionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The KMS key that should be used for KMS encryption in the new replica. To specify a key, use its key ID, Amazon Resource Name (ARN), alias name, or alias ARN. Note that you should only provide this parameter if the key is different from the default DynamoDB KMS key alias/aws/dynamodb.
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

    /// <summary>
    /// Replica-specific global secondary index settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalSecondaryIndexes")]
    public IReadOnlyList<ReplicaGlobalSecondaryIndex>? GlobalSecondaryIndexes { get; init; }

    /// <summary>
    /// Replica-specific table class. If not specified, uses the source table's table class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableClassOverride")]
    public TableClassOverride? TableClassOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateReplicationGroupMemberAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegionName.ValueEquals(other.RegionName)
            && KmsMasterKeyId.ValueEquals(other.KmsMasterKeyId)
            && ProvisionedThroughputOverride.ValueEquals(other.ProvisionedThroughputOverride)
            && OnDemandThroughputOverride.ValueEquals(other.OnDemandThroughputOverride)
            && GlobalSecondaryIndexes.ValueEquals(other.GlobalSecondaryIndexes)
            && TableClassOverride.ValueEquals(other.TableClassOverride)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegionName);
        hash.AddValue(KmsMasterKeyId);
        hash.AddValue(ProvisionedThroughputOverride);
        hash.AddValue(OnDemandThroughputOverride);
        hash.AddValue(GlobalSecondaryIndexes);
        hash.AddValue(TableClassOverride);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
