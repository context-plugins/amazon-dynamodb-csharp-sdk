using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record ReplicaGlobalSecondaryIndex
{
    /// <summary>
    /// The name of the global secondary index.
    /// </summary>
    [JsonPropertyName("IndexName")]
    public required string IndexName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedThroughputOverride")]
    public ProvisionedThroughputOverride? ProvisionedThroughputOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandThroughputOverride")]
    public OnDemandThroughputOverride? OnDemandThroughputOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
