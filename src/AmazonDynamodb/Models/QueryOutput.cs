using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record QueryOutput
{
    /// <summary>
    /// An array of item attributes that match the query criteria. Each element in this array consists of an attribute name and the value for that attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Items")]
    public IReadOnlyList<AttributeValue>? Items { get; init; }

    /// <summary>
    /// The number of items in the response. If you used a QueryFilter in the request, then Count is the number of items returned after the filter was applied, and ScannedCount is the number of matching items before the filter was applied. If you did not use a filter in the request, then Count and ScannedCount are the same.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Count")]
    public int? Count { get; init; }

    /// <summary>
    /// The number of items evaluated, before any QueryFilter is applied. A high ScannedCount value with few, or no, Count results indicates an inefficient Query operation. For more information, see Count and ScannedCount in the Amazon DynamoDB Developer Guide. If you did not use a filter in the request, then ScannedCount is the same as Count.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScannedCount")]
    public int? ScannedCount { get; init; }

    /// <summary>
    /// The primary key of the item where the operation stopped, inclusive of the previous result set. Use this value to start a new operation, excluding this value in the new request. If LastEvaluatedKey is empty, then the "last page" of results has been processed and there is no more data to be retrieved. If LastEvaluatedKey is not empty, it does not necessarily mean that there is more data in the result set. The only way to know when you have reached the end of the result set is when LastEvaluatedKey is empty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastEvaluatedKey")]
    public IReadOnlyDictionary<string, AttributeValue>? LastEvaluatedKey
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsumedCapacity")]
    public ConsumedCapacity? ConsumedCapacity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueryOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Items.ValueEquals(other.Items)
            && Count.ValueEquals(other.Count)
            && ScannedCount.ValueEquals(other.ScannedCount)
            && LastEvaluatedKey.ValueEquals(other.LastEvaluatedKey)
            && ConsumedCapacity.ValueEquals(other.ConsumedCapacity)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Items);
        hash.AddValue(Count);
        hash.AddValue(ScannedCount);
        hash.AddValue(LastEvaluatedKey);
        hash.AddValue(ConsumedCapacity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
