using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record BatchStatementRequest
{
    /// <summary>
    /// A valid PartiQL statement.
    /// </summary>
    [JsonPropertyName("Statement")]
    public required string Statement
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The parameters associated with a PartiQL statement in the batch request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Parameters")]
    public IReadOnlyList<AttributeValue>? Parameters { get; init; }

    /// <summary>
    /// The read consistency of the PartiQL batch request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsistentRead")]
    public bool? ConsistentRead { get; init; }

    /// <summary>
    /// An optional parameter that returns the item attributes for a PartiQL batch request operation that failed a condition check. There is no additional cost associated with requesting a return value aside from the small network and processing overhead of receiving a larger response. No read capacity units are consumed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnValuesOnConditionCheckFailure")]
    public ReturnValuesOnConditionCheckFailure? ReturnValuesOnConditionCheckFailure { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchStatementRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Statement.ValueEquals(other.Statement)
            && Parameters.ValueEquals(other.Parameters)
            && ConsistentRead.ValueEquals(other.ConsistentRead)
            && ReturnValuesOnConditionCheckFailure.ValueEquals(other.ReturnValuesOnConditionCheckFailure)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Statement);
        hash.AddValue(Parameters);
        hash.AddValue(ConsistentRead);
        hash.AddValue(ReturnValuesOnConditionCheckFailure);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
