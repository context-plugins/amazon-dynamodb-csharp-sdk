using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record UpdateKinesisStreamingDestinationOutput
{
    /// <summary>
    /// The table name for the Kinesis streaming destination output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableName")]
    public string? TableName { get; init; }

    /// <summary>
    /// The ARN for the Kinesis stream input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamArn")]
    public string? StreamArn { get; init; }

    /// <summary>
    /// The status of the attempt to update the Kinesis streaming destination output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationStatus")]
    public DestinationStatusUpdateKinesisStreamingDestinationOutput? DestinationStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateKinesisStreamingConfiguration")]
    public UpdateKinesisStreamingConfiguration? UpdateKinesisStreamingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
