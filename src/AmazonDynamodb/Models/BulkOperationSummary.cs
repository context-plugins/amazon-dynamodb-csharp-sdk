using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record BulkOperationSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bulk operation.
    /// </summary>
    [JsonPropertyName("BulkOperationArn")]
    public required string BulkOperationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the bulk operation.
    /// </summary>
    [JsonPropertyName("BulkOperationStatus")]
    public required BulkOperationStatusBulkOperationSummary BulkOperationStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when DynamoDB accepted the start request.
    /// </summary>
    [JsonPropertyName("StartTime")]
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The time when the operation reached a terminal status. DynamoDB omits this value while the operation remains in progress.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
