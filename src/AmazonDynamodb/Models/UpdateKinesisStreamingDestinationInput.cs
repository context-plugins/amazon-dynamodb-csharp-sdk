using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record UpdateKinesisStreamingDestinationInput
{
    /// <summary>
    /// The table name for the Kinesis streaming destination input. You can also provide the ARN of the table in this parameter.
    /// </summary>
    [JsonPropertyName("TableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the Kinesis stream input.
    /// </summary>
    [JsonPropertyName("StreamArn")]
    public required string StreamArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateKinesisStreamingConfiguration")]
    public UpdateKinesisStreamingConfiguration? UpdateKinesisStreamingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
