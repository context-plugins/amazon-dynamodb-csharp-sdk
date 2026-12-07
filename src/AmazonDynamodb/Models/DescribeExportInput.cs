using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record DescribeExportInput
{
    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the export.
    /// </summary>
    [JsonPropertyName("ExportArn")]
    public required string ExportArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
