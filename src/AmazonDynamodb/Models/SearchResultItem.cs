using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record SearchResultItem
{
    /// <summary>
    /// A map of attribute names to AttributeValue objects, representing the projected attributes of the item returned by the vector search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Item")]
    public IReadOnlyDictionary<string, AttributeValue>? Item
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The similarity score for this item relative to the search vector. The interpretation depends on the distance function configured for the vector index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Score")]
    public double? Score { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchResultItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Item.ValueEquals(other.Item)
            && Score.ValueEquals(other.Score)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Item);
        hash.AddValue(Score);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
