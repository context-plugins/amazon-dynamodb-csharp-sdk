using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record DescribeGlobalTableSettingsInput
{
    /// <summary>
    /// The name of the global table to describe.
    /// </summary>
    [JsonPropertyName("GlobalTableName")]
    public required string GlobalTableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
