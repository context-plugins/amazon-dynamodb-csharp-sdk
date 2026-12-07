using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record CreateGlobalTableInput
{
    /// <summary>
    /// The global table name.
    /// </summary>
    [JsonPropertyName("GlobalTableName")]
    public required string GlobalTableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Regions where the global table needs to be created.
    /// </summary>
    [JsonPropertyName("ReplicationGroup")]
    public required IReadOnlyList<Replica> ReplicationGroup
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateGlobalTableInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GlobalTableName.ValueEquals(other.GlobalTableName)
            && ReplicationGroup.ValueEquals(other.ReplicationGroup)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GlobalTableName);
        hash.AddValue(ReplicationGroup);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
