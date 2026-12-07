using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record BatchGetItemOutput
{
    /// <summary>
    /// A map of table name or table ARN to a list of items. Each object in Responses consists of a table name or ARN, along with a map of attribute data consisting of the data type and attribute value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Responses")]
    public IReadOnlyDictionary<string, JsonElement>? Responses
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A map of tables and their respective keys that were not processed with the current response. The UnprocessedKeys value is in the same form as RequestItems, so the value can be provided directly to a subsequent BatchGetItem operation. For more information, see RequestItems in the Request Parameters section. Each element consists of: Keys - An array of primary key attribute values that define specific items in the table. ProjectionExpression - One or more attributes to be retrieved from the table or index. By default, all attributes are returned. If a requested attribute is not found, it does no
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnprocessedKeys")]
    public IReadOnlyDictionary<string, KeysAndAttributes>? UnprocessedKeys
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The read capacity units consumed by the entire BatchGetItem operation. Each element consists of: TableName - The table that consumed the provisioned throughput. CapacityUnits - The total number of capacity units consumed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsumedCapacity")]
    public IReadOnlyList<ConsumedCapacity>? ConsumedCapacity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetItemOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Responses.ValueEquals(other.Responses)
            && UnprocessedKeys.ValueEquals(other.UnprocessedKeys)
            && ConsumedCapacity.ValueEquals(other.ConsumedCapacity)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Responses);
        hash.AddValue(UnprocessedKeys);
        hash.AddValue(ConsumedCapacity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
