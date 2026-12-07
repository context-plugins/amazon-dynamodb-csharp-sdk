using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record TableWarmThroughputDescription
{
    /// <summary>
    /// Represents the base table's warm throughput value in read units per second.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadUnitsPerSecond")]
    public int? ReadUnitsPerSecond { get; init; }

    /// <summary>
    /// Represents the base table's warm throughput value in write units per second.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WriteUnitsPerSecond")]
    public int? WriteUnitsPerSecond { get; init; }

    /// <summary>
    /// Represents warm throughput value of the base table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusTableWarmThroughputDescription? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
