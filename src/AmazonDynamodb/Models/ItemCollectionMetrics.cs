using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record ItemCollectionMetrics
{
    /// <summary>
    /// The partition key value of the item collection. This value is the same as the partition key value of the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ItemCollectionKey")]
    public IReadOnlyDictionary<string, AttributeValue>? ItemCollectionKey
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// An estimate of item collection size, in gigabytes. This value is a two-element array containing a lower bound and an upper bound for the estimate. The estimate includes the size of all the items in the table, plus the size of all attributes projected into all of the local secondary indexes on that table. Use this estimate to measure whether a local secondary index is approaching its size limit. The estimate is subject to change over time; therefore, do not rely on the precision or accuracy of the estimate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SizeEstimateRangeGB")]
    public IReadOnlyList<double>? SizeEstimateRangeGb { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ItemCollectionMetrics? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ItemCollectionKey.ValueEquals(other.ItemCollectionKey)
            && SizeEstimateRangeGb.ValueEquals(other.SizeEstimateRangeGb)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ItemCollectionKey);
        hash.AddValue(SizeEstimateRangeGb);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
