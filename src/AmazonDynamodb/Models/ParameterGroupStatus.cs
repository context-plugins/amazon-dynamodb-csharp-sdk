using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record ParameterGroupStatus
{
    /// <summary>
    /// The name of the parameter group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterGroupName")]
    public string? ParameterGroupName { get; init; }

    /// <summary>
    /// The status of parameter updates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterApplyStatus")]
    public string? ParameterApplyStatus { get; init; }

    /// <summary>
    /// The node IDs of one or more nodes to be rebooted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeIdsToReboot")]
    public IReadOnlyList<string>? NodeIdsToReboot { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ParameterGroupStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ParameterGroupName.ValueEquals(other.ParameterGroupName)
            && ParameterApplyStatus.ValueEquals(other.ParameterApplyStatus)
            && NodeIdsToReboot.ValueEquals(other.NodeIdsToReboot)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ParameterGroupName);
        hash.AddValue(ParameterApplyStatus);
        hash.AddValue(NodeIdsToReboot);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
