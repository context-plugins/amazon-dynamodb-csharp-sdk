using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record DescribeGlobalTableSettingsOutput
{
    /// <summary>
    /// The name of the global table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTableName")]
    public string? GlobalTableName { get; init; }

    /// <summary>
    /// The Region-specific settings for the global table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaSettings")]
    public IReadOnlyList<ReplicaSettingsDescription>? ReplicaSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeGlobalTableSettingsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GlobalTableName.ValueEquals(other.GlobalTableName)
            && ReplicaSettings.ValueEquals(other.ReplicaSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GlobalTableName);
        hash.AddValue(ReplicaSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
