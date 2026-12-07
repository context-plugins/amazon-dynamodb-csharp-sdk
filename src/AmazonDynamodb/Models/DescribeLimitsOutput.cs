using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record DescribeLimitsOutput
{
    /// <summary>
    /// The maximum total read capacity units that your account allows you to provision across all of your tables in this Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountMaxReadCapacityUnits")]
    public int? AccountMaxReadCapacityUnits { get; init; }

    /// <summary>
    /// The maximum total write capacity units that your account allows you to provision across all of your tables in this Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountMaxWriteCapacityUnits")]
    public int? AccountMaxWriteCapacityUnits { get; init; }

    /// <summary>
    /// The maximum read capacity units that your account allows you to provision for a new table that you are creating in this Region, including the read capacity units provisioned for its global secondary indexes (GSIs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableMaxReadCapacityUnits")]
    public int? TableMaxReadCapacityUnits { get; init; }

    /// <summary>
    /// The maximum write capacity units that your account allows you to provision for a new table that you are creating in this Region, including the write capacity units provisioned for its global secondary indexes (GSIs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableMaxWriteCapacityUnits")]
    public int? TableMaxWriteCapacityUnits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
