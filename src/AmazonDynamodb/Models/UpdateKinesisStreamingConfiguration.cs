using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record UpdateKinesisStreamingConfiguration
{
    /// <summary>
    /// Enables updating the precision of Kinesis data stream timestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApproximateCreationDateTimePrecision")]
    public ApproximateCreationDateTimePrecisionUpdateKinesisStreamingConfiguration? ApproximateCreationDateTimePrecision { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
