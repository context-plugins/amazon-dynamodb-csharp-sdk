using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record GlobalSecondaryIndex
{
    /// <summary>
    /// The name of the global secondary index. The name must be unique among all other indexes on this table.
    /// </summary>
    [JsonPropertyName("IndexName")]
    public required string IndexName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The complete key schema for a global secondary index, which consists of one or more pairs of attribute names and key types: HASH - partition key RANGE - sort key The partition key of an item is also known as its hash attribute. The term "hash attribute" derives from DynamoDB's usage of an internal hash function to evenly distribute data items across partitions, based on their partition key values. The sort key of an item is also known as its range attribute. The term "range attribute" derives from the way DynamoDB stores items with the same partition key physically close together, in sorted or
    /// </summary>
    [JsonPropertyName("KeySchema")]
    public required IReadOnlyList<KeySchemaElement> KeySchema
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Projection")]
    public required Projection Projection
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedThroughput")]
    public ProvisionedThroughput? ProvisionedThroughput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandThroughput")]
    public OnDemandThroughput? OnDemandThroughput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmThroughput")]
    public WarmThroughput? WarmThroughput { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlobalSecondaryIndex? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IndexName.ValueEquals(other.IndexName)
            && KeySchema.ValueEquals(other.KeySchema)
            && Projection.ValueEquals(other.Projection)
            && ProvisionedThroughput.ValueEquals(other.ProvisionedThroughput)
            && OnDemandThroughput.ValueEquals(other.OnDemandThroughput)
            && WarmThroughput.ValueEquals(other.WarmThroughput)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IndexName);
        hash.AddValue(KeySchema);
        hash.AddValue(Projection);
        hash.AddValue(ProvisionedThroughput);
        hash.AddValue(OnDemandThroughput);
        hash.AddValue(WarmThroughput);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
