using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record BulkOperationUsage
{
    /// <summary>
    /// The name or ARN of the table associated with the reported usage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableName")]
    public string? TableName { get; init; }

    /// <summary>
    /// The total number of bulk put bytes used by the operation. This value excludes bulk put vector bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BulkPutBytes")]
    public int? BulkPutBytes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Table")]
    public BulkOperationBytes? Table { get; init; }

    /// <summary>
    /// The bulk put bytes used on each local secondary index affected by the operation, keyed by index name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalSecondaryIndexes")]
    public IReadOnlyDictionary<string, BulkOperationBytes>? LocalSecondaryIndexes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The bulk put bytes used on each global secondary index affected by the operation, keyed by index name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalSecondaryIndexes")]
    public IReadOnlyDictionary<string, BulkOperationBytes>? GlobalSecondaryIndexes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The bulk put vector bytes used on each vector index affected by the operation, keyed by index name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VectorIndexes")]
    public IReadOnlyDictionary<string, BulkOperationVectorBytes>? VectorIndexes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BulkOperationUsage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TableName.ValueEquals(other.TableName)
            && BulkPutBytes.ValueEquals(other.BulkPutBytes)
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
        hash.AddValue(BulkPutBytes);
        hash.AddValue(Table);
        hash.AddValue(LocalSecondaryIndexes);
        hash.AddValue(GlobalSecondaryIndexes);
        hash.AddValue(VectorIndexes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
