using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record DeleteReplicaAction
{
    /// <summary>
    /// The Region of the replica to be removed.
    /// </summary>
    [JsonPropertyName("RegionName")]
    public required string RegionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
