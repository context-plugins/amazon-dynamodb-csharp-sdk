using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record BatchWriteItemInput
{
    /// <summary>
    /// A map of one or more table names or table ARNs and, for each table, a list of operations to be performed (DeleteRequest or PutRequest). Each element in the map consists of the following: DeleteRequest - Perform a DeleteItem operation on the specified item. The item to be deleted is identified by a Key subelement: Key - A map of primary key attribute values that uniquely identify the item. Each entry in this map consists of an attribute name and an attribute value. For each primary key, you must provide all of the key attributes. For example, with a simple primary key, you only need to provide
    /// </summary>
    [JsonPropertyName("RequestItems")]
    public required IReadOnlyDictionary<string, JsonElement> RequestItems
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnConsumedCapacity")]
    public ReturnConsumedCapacity? ReturnConsumedCapacity { get; init; }

    /// <summary>
    /// Determines whether item collection metrics are returned. If set to SIZE, the response includes statistics about item collections, if any, that were modified during the operation are returned in the response. If set to NONE (the default), no statistics are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnItemCollectionMetrics")]
    public ReturnItemCollectionMetrics? ReturnItemCollectionMetrics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchWriteItemInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RequestItems.ValueEquals(other.RequestItems)
            && ReturnConsumedCapacity.ValueEquals(other.ReturnConsumedCapacity)
            && ReturnItemCollectionMetrics.ValueEquals(other.ReturnItemCollectionMetrics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RequestItems);
        hash.AddValue(ReturnConsumedCapacity);
        hash.AddValue(ReturnItemCollectionMetrics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
