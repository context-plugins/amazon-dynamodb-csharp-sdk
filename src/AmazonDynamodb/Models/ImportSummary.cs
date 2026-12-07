using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record ImportSummary
{
    /// <summary>
    /// The Amazon Resource Number (ARN) corresponding to the import request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportArn")]
    public string? ImportArn { get; init; }

    /// <summary>
    /// The status of the import operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportStatus")]
    public ImportStatusImportSummary? ImportStatus { get; init; }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the table being imported into.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableArn")]
    public string? TableArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BucketSource")]
    public S3BucketSource? S3BucketSource { get; init; }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the Cloudwatch Log Group associated with this import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLogGroupArn")]
    public string? CloudWatchLogGroupArn { get; init; }

    /// <summary>
    /// The format of the source data. Valid values are CSV, DYNAMODB_JSON or ION.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputFormat")]
    public InputFormatImportSummary? InputFormat { get; init; }

    /// <summary>
    /// The time at which this import task began.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time at which this import task ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
