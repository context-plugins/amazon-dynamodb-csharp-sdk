using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record DeleteVectorIndexAction
{
    /// <summary>
    /// The name of the vector index to delete.
    /// </summary>
    [JsonPropertyName("IndexName")]
    public required string IndexName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
