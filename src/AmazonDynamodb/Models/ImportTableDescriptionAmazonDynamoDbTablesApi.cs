using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record ImportTableDescriptionAmazonDynamoDbTablesApi
{
    /// <summary>
    /// The Amazon Resource Number (ARN) corresponding to the import request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportArn")]
    public string? ImportArn { get; init; }

    /// <summary>
    /// The status of the import.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportStatus")]
    public ImportStatus? ImportStatus { get; init; }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the table being imported into.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableArn")]
    public string? TableArn { get; init; }

    /// <summary>
    /// The table id corresponding to the table created by import table process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableId")]
    public string? TableId { get; init; }

    /// <summary>
    /// The client token that was provided for the import task. Reusing the client token on retry makes a call to ImportTable idempotent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BucketSource")]
    public S3BucketSource? S3BucketSource { get; init; }

    /// <summary>
    /// The number of errors occurred on importing the source file into the target table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorCount")]
    public int? ErrorCount { get; init; }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the Cloudwatch Log Group associated with the target table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLogGroupArn")]
    public string? CloudWatchLogGroupArn { get; init; }

    /// <summary>
    /// The format of the source data going into the target table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputFormat")]
    public InputFormatAmazonDynamoDbExportsImportsApi? InputFormat { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputFormatOptions")]
    public InputFormatOptions? InputFormatOptions { get; init; }

    /// <summary>
    /// The compression options for the data that has been imported into the target table. The values are NONE, GZIP, or ZSTD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputCompressionType")]
    public InputCompressionTypeAmazonDynamoDbExportsImportsApi? InputCompressionType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableCreationParameters")]
    public TableCreationParametersAmazonDynamoDbTablesApi? TableCreationParameters { get; init; }

    /// <summary>
    /// The time when this import task started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time at which the creation of the table associated with this import task completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The total size of data processed from the source file, in Bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessedSizeBytes")]
    public int? ProcessedSizeBytes { get; init; }

    /// <summary>
    /// The total number of items processed from the source file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessedItemCount")]
    public int? ProcessedItemCount { get; init; }

    /// <summary>
    /// The number of items successfully imported into the new table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportedItemCount")]
    public int? ImportedItemCount { get; init; }

    /// <summary>
    /// The error code corresponding to the failure that the import job ran into during execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureCode")]
    public string? FailureCode { get; init; }

    /// <summary>
    /// The error message corresponding to the failure that the import job ran into during execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureMessage")]
    public string? FailureMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
