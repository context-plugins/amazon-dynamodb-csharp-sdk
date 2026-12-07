using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record GlobalSecondaryIndexDescription
{
    /// <summary>
    /// The name of the global secondary index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexName")]
    public string? IndexName { get; init; }

    /// <summary>
    /// The complete key schema for a global secondary index, which consists of one or more pairs of attribute names and key types: HASH - partition key RANGE - sort key The partition key of an item is also known as its hash attribute. The term "hash attribute" derives from DynamoDB's usage of an internal hash function to evenly distribute data items across partitions, based on their partition key values. The sort key of an item is also known as its range attribute. The term "range attribute" derives from the way DynamoDB stores items with the same partition key physically close together, in sorted or
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeySchema")]
    public IReadOnlyList<KeySchemaElement>? KeySchema { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Projection")]
    public Projection? Projection { get; init; }

    /// <summary>
    /// The current state of the global secondary index: CREATING - The index is being created. UPDATING - The index is being updated. DELETING - The index is being deleted. ACTIVE - The index is ready for use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexStatus")]
    public IndexStatus? IndexStatus { get; init; }

    /// <summary>
    /// Indicates whether the index is currently backfilling. Backfilling is the process of reading items from the table and determining whether they can be added to the index. (Not all items will qualify: For example, a partition key cannot have any duplicate values.) If an item can be added to the index, DynamoDB will do so. After all items have been processed, the backfilling operation is complete and Backfilling is false. You can delete an index that is being created during the Backfilling phase when IndexStatus is set to CREATING and Backfilling is true. You can't delete the index that is being c
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Backfilling")]
    public bool? Backfilling { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedThroughput")]
    public ProvisionedThroughputDescription? ProvisionedThroughput { get; init; }

    /// <summary>
    /// The total size of the specified index, in bytes. DynamoDB updates this value approximately every six hours. Recent changes might not be reflected in this value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexSizeBytes")]
    public int? IndexSizeBytes { get; init; }

    /// <summary>
    /// The number of items in the specified index. DynamoDB updates this value approximately every six hours. Recent changes might not be reflected in this value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ItemCount")]
    public int? ItemCount { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexArn")]
    public string? IndexArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandThroughput")]
    public OnDemandThroughput? OnDemandThroughput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmThroughput")]
    public GlobalSecondaryIndexWarmThroughputDescription? WarmThroughput { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlobalSecondaryIndexDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IndexName.ValueEquals(other.IndexName)
            && KeySchema.ValueEquals(other.KeySchema)
            && Projection.ValueEquals(other.Projection)
            && IndexStatus.ValueEquals(other.IndexStatus)
            && Backfilling.ValueEquals(other.Backfilling)
            && ProvisionedThroughput.ValueEquals(other.ProvisionedThroughput)
            && IndexSizeBytes.ValueEquals(other.IndexSizeBytes)
            && ItemCount.ValueEquals(other.ItemCount)
            && IndexArn.ValueEquals(other.IndexArn)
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
        hash.AddValue(IndexStatus);
        hash.AddValue(Backfilling);
        hash.AddValue(ProvisionedThroughput);
        hash.AddValue(IndexSizeBytes);
        hash.AddValue(ItemCount);
        hash.AddValue(IndexArn);
        hash.AddValue(OnDemandThroughput);
        hash.AddValue(WarmThroughput);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
