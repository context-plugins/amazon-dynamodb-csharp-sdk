using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record Endpoint
{
    /// <summary>
    /// IP address of the endpoint.
    /// </summary>
    [JsonPropertyName("Address")]
    public required string Address
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Endpoint cache time to live (TTL) value.
    /// </summary>
    [JsonPropertyName("CachePeriodInMinutes")]
    public required int CachePeriodInMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
