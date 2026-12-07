using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record AutoScalingSettingsDescription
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
    /// Role ARN used for configuring the auto scaling policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoScalingRoleArn")]
    public string? AutoScalingRoleArn { get; init; }

    /// <summary>
    /// Information about the scaling policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScalingPolicies")]
    public IReadOnlyList<AutoScalingPolicyDescription>? ScalingPolicies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutoScalingSettingsDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MinimumUnits.ValueEquals(other.MinimumUnits)
            && MaximumUnits.ValueEquals(other.MaximumUnits)
            && AutoScalingDisabled.ValueEquals(other.AutoScalingDisabled)
            && AutoScalingRoleArn.ValueEquals(other.AutoScalingRoleArn)
            && ScalingPolicies.ValueEquals(other.ScalingPolicies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MinimumUnits);
        hash.AddValue(MaximumUnits);
        hash.AddValue(AutoScalingDisabled);
        hash.AddValue(AutoScalingRoleArn);
        hash.AddValue(ScalingPolicies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
