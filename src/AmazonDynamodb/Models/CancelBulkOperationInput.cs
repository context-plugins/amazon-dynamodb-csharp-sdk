using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record CancelBulkOperationInput
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bulk operation to cancel.
    /// </summary>
    [JsonPropertyName("BulkOperationArn")]
    public required string BulkOperationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
