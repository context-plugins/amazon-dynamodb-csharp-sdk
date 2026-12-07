using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record GlobalTableDescription
{
    /// <summary>
    /// The Regions where the global table has replicas.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroup")]
    public IReadOnlyList<ReplicaDescription>? ReplicationGroup { get; init; }

    /// <summary>
    /// The unique identifier of the global table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTableArn")]
    public string? GlobalTableArn { get; init; }

    /// <summary>
    /// The creation time of the global table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDateTime")]
    public DateTimeOffset? CreationDateTime { get; init; }

    /// <summary>
    /// The current state of the global table: CREATING - The global table is being created. UPDATING - The global table is being updated. DELETING - The global table is being deleted. ACTIVE - The global table is ready for use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTableStatus")]
    public GlobalTableStatus? GlobalTableStatus { get; init; }

    /// <summary>
    /// The global table name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTableName")]
    public string? GlobalTableName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlobalTableDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationGroup.ValueEquals(other.ReplicationGroup)
            && GlobalTableArn.ValueEquals(other.GlobalTableArn)
            && CreationDateTime.ValueEquals(other.CreationDateTime)
            && GlobalTableStatus.ValueEquals(other.GlobalTableStatus)
            && GlobalTableName.ValueEquals(other.GlobalTableName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationGroup);
        hash.AddValue(GlobalTableArn);
        hash.AddValue(CreationDateTime);
        hash.AddValue(GlobalTableStatus);
        hash.AddValue(GlobalTableName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
