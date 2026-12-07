using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record GlobalSecondaryIndexWarmThroughputDescription
{
    /// <summary>
    /// Represents warm throughput read units per second value for a global secondary index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadUnitsPerSecond")]
    public int? ReadUnitsPerSecond { get; init; }

    /// <summary>
    /// Represents warm throughput write units per second value for a global secondary index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WriteUnitsPerSecond")]
    public int? WriteUnitsPerSecond { get; init; }

    /// <summary>
    /// Represents the warm throughput status being created or updated on a global secondary index. The status can only be UPDATING or ACTIVE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusGlobalSecondaryIndexWarmThroughputDescription? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
