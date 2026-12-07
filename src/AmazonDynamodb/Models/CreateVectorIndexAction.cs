using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record CreateVectorIndexAction
{
    /// <summary>
    /// The name of the vector index. Must be unique within the table.
    /// </summary>
    [JsonPropertyName("IndexName")]
    public required string IndexName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("VectorAttribute")]
    public required VectorAttributeDefinition VectorAttribute
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The partition key and inline filter attribute definitions for the vector index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SearchSchema")]
    public IReadOnlyList<SearchSchemaElement>? SearchSchema { get; init; }

    [JsonPropertyName("Projection")]
    public required Projection Projection
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of dimensions in each vector.
    /// </summary>
    [JsonPropertyName("Dimensions")]
    public required int Dimensions { get; init; }

    /// <summary>
    /// The distance function used to calculate similarity. Valid values: COSINE, EUCLIDEAN, DOT_PRODUCT.
    /// </summary>
    [JsonPropertyName("DistanceFunction")]
    public required DistanceFunctionCreateVectorIndexAction DistanceFunction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateVectorIndexAction? other)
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
