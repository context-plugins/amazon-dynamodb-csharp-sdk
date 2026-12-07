using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record AutoScalingSettingsUpdate
{
    /// <summary>
    /// The minimum capacity units that a global table or global secondary index should be scaled down to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinimumUnits")]
    public int? MinimumUnits { get; init; }

    /// <summary>
    /// The maximum capacity units that a global table or global secondary index should be scaled up to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumUnits")]
    public int? MaximumUnits { get; init; }

    /// <summary>
    /// Disabled auto scaling for this global table or global secondary index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoScalingDisabled")]
    public bool? AutoScalingDisabled { get; init; }

    /// <summary>
    /// Role ARN used for configuring auto scaling policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoScalingRoleArn")]
    public string? AutoScalingRoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScalingPolicyUpdate")]
    public AutoScalingPolicyUpdate? ScalingPolicyUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
