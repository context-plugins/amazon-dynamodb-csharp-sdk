using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record ConsumedCapacity
{
    /// <summary>
    /// The name of the table that was affected by the operation. If you had specified the Amazon Resource Name (ARN) of a table in the input, you'll see the table ARN in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableName")]
    public string? TableName { get; init; }

    /// <summary>
    /// The total number of capacity units consumed by the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityUnits")]
    public double? CapacityUnits { get; init; }

    /// <summary>
    /// The total number of read capacity units consumed by the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadCapacityUnits")]
    public double? ReadCapacityUnits { get; init; }

    /// <summary>
    /// The total number of write capacity units consumed by the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WriteCapacityUnits")]
    public double? WriteCapacityUnits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Table")]
    public Capacity? Table { get; init; }

    /// <summary>
    /// The amount of throughput consumed on each local index affected by the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalSecondaryIndexes")]
    public IReadOnlyDictionary<string, Capacity>? LocalSecondaryIndexes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The amount of throughput consumed on each global index affected by the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalSecondaryIndexes")]
    public IReadOnlyDictionary<string, Capacity>? GlobalSecondaryIndexes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The amount of throughput consumed on each vector index affected by the operation. Each entry contains VectorWriteRequestBytes (for write operations) or VectorSearchRequestBytes (for search operations).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VectorIndexes")]
    public IReadOnlyDictionary<string, VectorCapacity>? VectorIndexes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConsumedCapacity? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TableName.ValueEquals(other.TableName)
            && CapacityUnits.ValueEquals(other.CapacityUnits)
            && ReadCapacityUnits.ValueEquals(other.ReadCapacityUnits)
            && WriteCapacityUnits.ValueEquals(other.WriteCapacityUnits)
            && Table.ValueEquals(other.Table)
            && LocalSecondaryIndexes.ValueEquals(other.LocalSecondaryIndexes)
            && GlobalSecondaryIndexes.ValueEquals(other.GlobalSecondaryIndexes)
            && VectorIndexes.ValueEquals(other.VectorIndexes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TableName);
        hash.AddValue(CapacityUnits);
        hash.AddValue(ReadCapacityUnits);
        hash.AddValue(WriteCapacityUnits);
        hash.AddValue(Table);
        hash.AddValue(LocalSecondaryIndexes);
        hash.AddValue(GlobalSecondaryIndexes);
        hash.AddValue(VectorIndexes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
