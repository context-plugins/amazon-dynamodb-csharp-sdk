using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record DecreaseReplicationFactorRequest
{
    /// <summary>
    /// The name of the DAX cluster from which you want to remove nodes.
    /// </summary>
    [JsonPropertyName("ClusterName")]
    public required string ClusterName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new number of nodes for the DAX cluster.
    /// </summary>
    [JsonPropertyName("NewReplicationFactor")]
    public required int NewReplicationFactor { get; init; }

    /// <summary>
    /// The Availability Zone(s) from which to remove nodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// The unique identifiers of the nodes to be removed from the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeIdsToRemove")]
    public IReadOnlyList<string>? NodeIdsToRemove { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DecreaseReplicationFactorRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterName.ValueEquals(other.ClusterName)
            && NewReplicationFactor.ValueEquals(other.NewReplicationFactor)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && NodeIdsToRemove.ValueEquals(other.NodeIdsToRemove)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterName);
        hash.AddValue(NewReplicationFactor);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(NodeIdsToRemove);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
