using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record Capacity
{
    /// <summary>
    /// The total number of read capacity units consumed on a table or an index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadCapacityUnits")]
    public double? ReadCapacityUnits { get; init; }

    /// <summary>
    /// The total number of write capacity units consumed on a table or an index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WriteCapacityUnits")]
    public double? WriteCapacityUnits { get; init; }

    /// <summary>
    /// The total number of capacity units consumed on a table or an index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityUnits")]
    public double? CapacityUnits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
