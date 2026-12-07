using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record BatchExecuteStatementOutput
{
    /// <summary>
    /// The response to each PartiQL statement in the batch. The values of the list are ordered according to the ordering of the request statements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Responses")]
    public IReadOnlyList<BatchStatementResponse>? Responses { get; init; }

    /// <summary>
    /// The capacity units consumed by the entire operation. The values of the list are ordered according to the ordering of the statements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsumedCapacity")]
    public IReadOnlyList<ConsumedCapacity>? ConsumedCapacity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchExecuteStatementOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Responses.ValueEquals(other.Responses)
            && ConsumedCapacity.ValueEquals(other.ConsumedCapacity)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Responses);
        hash.AddValue(ConsumedCapacity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
