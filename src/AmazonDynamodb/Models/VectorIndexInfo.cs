using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record VectorIndexInfo
{
    /// <summary>
    /// The name of the vector index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexName")]
    public string? IndexName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VectorAttribute")]
    public VectorAttributeDefinition? VectorAttribute { get; init; }

    /// <summary>
    /// The search schema that defines partition key and inline filter attributes for the vector index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SearchSchema")]
    public IReadOnlyList<SearchSchemaElement>? SearchSchema { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Projection")]
    public Projection? Projection { get; init; }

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
    public DistanceFunction? DistanceFunction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VectorIndexInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IndexName.ValueEquals(other.IndexName)
            && VectorAttribute.ValueEquals(other.VectorAttribute)
            && SearchSchema.ValueEquals(other.SearchSchema)
            && Projection.ValueEquals(other.Projection)
            && Dimensions.ValueEquals(other.Dimensions)
            && DistanceFunction.ValueEquals(other.DistanceFunction)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IndexName);
        hash.AddValue(VectorAttribute);
        hash.AddValue(SearchSchema);
        hash.AddValue(Projection);
        hash.AddValue(Dimensions);
        hash.AddValue(DistanceFunction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
