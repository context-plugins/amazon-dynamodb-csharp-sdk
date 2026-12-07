using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record SourceTableFeatureDetails
{
    /// <summary>
    /// Represents the LSI properties for the table when the backup was created. It includes the IndexName, KeySchema and Projection for the LSIs on the table at the time of backup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalSecondaryIndexes")]
    public IReadOnlyList<LocalSecondaryIndexInfo>? LocalSecondaryIndexes { get; init; }

    /// <summary>
    /// Represents the GSI properties for the table when the backup was created. It includes the IndexName, KeySchema, Projection, and ProvisionedThroughput for the GSIs on the table at the time of backup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalSecondaryIndexes")]
    public IReadOnlyList<GlobalSecondaryIndexInfo>? GlobalSecondaryIndexes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamDescription")]
    public StreamSpecification? StreamDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeToLiveDescription")]
    public TimeToLiveDescription? TimeToLiveDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SSEDescription")]
    public SseDescription? SseDescription { get; init; }

    /// <summary>
    /// The vector index properties for the table at the time the backup was created, including the index name, vector attribute, dimensions, distance function, search schema, and projection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VectorIndexes")]
    public IReadOnlyList<VectorIndexInfo>? VectorIndexes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SourceTableFeatureDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocalSecondaryIndexes.ValueEquals(other.LocalSecondaryIndexes)
            && GlobalSecondaryIndexes.ValueEquals(other.GlobalSecondaryIndexes)
            && StreamDescription.ValueEquals(other.StreamDescription)
            && TimeToLiveDescription.ValueEquals(other.TimeToLiveDescription)
            && SseDescription.ValueEquals(other.SseDescription)
            && VectorIndexes.ValueEquals(other.VectorIndexes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocalSecondaryIndexes);
        hash.AddValue(GlobalSecondaryIndexes);
        hash.AddValue(StreamDescription);
        hash.AddValue(TimeToLiveDescription);
        hash.AddValue(SseDescription);
        hash.AddValue(VectorIndexes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
