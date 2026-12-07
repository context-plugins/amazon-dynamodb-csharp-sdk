using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record KinesisDataStreamDestination
{
    /// <summary>
    /// The ARN for a specific Kinesis data stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamArn")]
    public string? StreamArn { get; init; }

    /// <summary>
    /// The current status of replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationStatus")]
    public DestinationStatus? DestinationStatus { get; init; }

    /// <summary>
    /// The human-readable string that corresponds to the replica status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationStatusDescription")]
    public string? DestinationStatusDescription { get; init; }

    /// <summary>
    /// The precision of the Kinesis data stream timestamp. The values are either MILLISECOND or MICROSECOND.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApproximateCreationDateTimePrecision")]
    public ApproximateCreationDateTimePrecision? ApproximateCreationDateTimePrecision { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
