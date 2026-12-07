using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record ExportSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the export.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportArn")]
    public string? ExportArn { get; init; }

    /// <summary>
    /// Export can be in one of the following states: IN_PROGRESS, COMPLETED, or FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportStatus")]
    public ExportStatus? ExportStatus { get; init; }

    /// <summary>
    /// The type of export that was performed. Valid values are FULL_EXPORT or INCREMENTAL_EXPORT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportType")]
    public ExportType? ExportType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
