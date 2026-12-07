using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record BulkOperationTableDetail
{
    /// <summary>
    /// The name or ARN of the table associated with the bulk operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableName")]
    public string? TableName { get; init; }

    /// <summary>
    /// The unique identifier of the table associated with the bulk operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableId")]
    public string? TableId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
