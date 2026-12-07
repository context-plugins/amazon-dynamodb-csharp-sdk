using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record RebootNodeRequest
{
    /// <summary>
    /// The name of the DAX cluster containing the node to be rebooted.
    /// </summary>
    [JsonPropertyName("ClusterName")]
    public required string ClusterName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The system-assigned ID of the node to be rebooted.
    /// </summary>
    [JsonPropertyName("NodeId")]
    public required string NodeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
