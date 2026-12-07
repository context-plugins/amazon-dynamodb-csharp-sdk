using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record UpdateGlobalTableInput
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
    /// A list of Regions that should be added or removed from the global table.
    /// </summary>
    [JsonPropertyName("ReplicaUpdates")]
    public required IReadOnlyList<ReplicaUpdate> ReplicaUpdates
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateGlobalTableInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GlobalTableName.ValueEquals(other.GlobalTableName)
            && ReplicaUpdates.ValueEquals(other.ReplicaUpdates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GlobalTableName);
        hash.AddValue(ReplicaUpdates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
