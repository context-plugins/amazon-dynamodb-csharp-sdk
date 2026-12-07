using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record DescribeImportInput
{
    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the table you're importing to.
    /// </summary>
    [JsonPropertyName("ImportArn")]
    public required string ImportArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
