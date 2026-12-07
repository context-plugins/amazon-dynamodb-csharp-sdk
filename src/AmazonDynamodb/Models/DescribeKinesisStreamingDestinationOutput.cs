using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record DescribeKinesisStreamingDestinationOutput
{
    /// <summary>
    /// The name of the table being described.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableName")]
    public string? TableName { get; init; }

    /// <summary>
    /// The list of replica structures for the table being described.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisDataStreamDestinations")]
    public IReadOnlyList<KinesisDataStreamDestination>? KinesisDataStreamDestinations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeKinesisStreamingDestinationOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TableName.ValueEquals(other.TableName)
            && KinesisDataStreamDestinations.ValueEquals(other.KinesisDataStreamDestinations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TableName);
        hash.AddValue(KinesisDataStreamDestinations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
