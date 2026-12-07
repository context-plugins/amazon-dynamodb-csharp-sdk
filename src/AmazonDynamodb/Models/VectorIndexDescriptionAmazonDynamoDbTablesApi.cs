using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record VectorIndexDescriptionAmazonDynamoDbTablesApi
{
    /// <summary>
    /// The name of the vector index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexName")]
    public string? IndexName { get; init; }

    /// <summary>
    /// The search schema that defines partition key and inline filter attributes for the vector index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SearchSchema")]
    public IReadOnlyList<SearchSchemaElement>? SearchSchema { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Projection")]
    public Projection? Projection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VectorAttribute")]
    public VectorAttributeDefinition? VectorAttribute { get; init; }

    /// <summary>
    /// The number of dimensions in each vector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dimensions")]
    public int? Dimensions { get; init; }

    /// <summary>
    /// The distance function used to calculate similarity between vectors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DistanceFunction")]
    public DistanceFunctionVectorIndexDescription? DistanceFunction { get; init; }

    /// <summary>
    /// The current state of the vector index: CREATING - The index is being created. ACTIVE - The index is ready for use. DELETING - The index is being deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexStatus")]
    public IndexStatusVectorIndexDescription? IndexStatus { get; init; }

    /// <summary>
    /// Specifies whether the index is currently backfilling. During backfill, SearchVectors operations might return incomplete results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Backfilling")]
    public bool? Backfilling { get; init; }

    /// <summary>
    /// The total size of the vector index, in bytes. Amazon DynamoDB updates this value approximately every six hours. Recent changes might not be reflected in this value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexSizeBytes")]
    public int? IndexSizeBytes { get; init; }

    /// <summary>
    /// The number of items indexed in the vector index. Amazon DynamoDB updates this value approximately every six hours. Recent changes might not be reflected in this value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ItemCount")]
    public int? ItemCount { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the vector index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexArn")]
    public string? IndexArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VectorIndexDescriptionAmazonDynamoDbTablesApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IndexName.ValueEquals(other.IndexName)
            && SearchSchema.ValueEquals(other.SearchSchema)
            && Projection.ValueEquals(other.Projection)
            && VectorAttribute.ValueEquals(other.VectorAttribute)
            && Dimensions.ValueEquals(other.Dimensions)
            && DistanceFunction.ValueEquals(other.DistanceFunction)
            && IndexStatus.ValueEquals(other.IndexStatus)
            && Backfilling.ValueEquals(other.Backfilling)
            && IndexSizeBytes.ValueEquals(other.IndexSizeBytes)
            && ItemCount.ValueEquals(other.ItemCount)
            && IndexArn.ValueEquals(other.IndexArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IndexName);
        hash.AddValue(SearchSchema);
        hash.AddValue(Projection);
        hash.AddValue(VectorAttribute);
        hash.AddValue(Dimensions);
        hash.AddValue(DistanceFunction);
        hash.AddValue(IndexStatus);
        hash.AddValue(Backfilling);
        hash.AddValue(IndexSizeBytes);
        hash.AddValue(ItemCount);
        hash.AddValue(IndexArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
