using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record CancelBulkOperationOutput
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bulk operation for which DynamoDB accepted the cancellation request.
    /// </summary>
    [JsonPropertyName("BulkOperationArn")]
    public required string BulkOperationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status returned after DynamoDB accepts the cancellation request. This value is CANCELLING. Use DescribeBulkOperation to determine when the operation reaches CANCELLED.
    /// </summary>
    [JsonPropertyName("BulkOperationStatus")]
    public required BulkOperationStatusCancelBulkOperationOutput BulkOperationStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
