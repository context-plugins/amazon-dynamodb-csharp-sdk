using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record SequenceNumberRange
{
    /// <summary>
    /// The first sequence number for the stream records contained within a shard. String contains numeric characters only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartingSequenceNumber")]
    public string? StartingSequenceNumber { get; init; }

    /// <summary>
    /// The last sequence number for the stream records contained within a shard. String contains numeric characters only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndingSequenceNumber")]
    public string? EndingSequenceNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
