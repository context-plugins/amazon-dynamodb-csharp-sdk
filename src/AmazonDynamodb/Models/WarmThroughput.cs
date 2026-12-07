using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record WarmThroughput
{
    /// <summary>
    /// Represents the number of read operations your base table can instantaneously support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadUnitsPerSecond")]
    public int? ReadUnitsPerSecond { get; init; }

    /// <summary>
    /// Represents the number of write operations your base table can instantaneously support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WriteUnitsPerSecond")]
    public int? WriteUnitsPerSecond { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
