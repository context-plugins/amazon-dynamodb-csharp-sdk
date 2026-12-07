using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record ExecuteTransactionInput
{
    /// <summary>
    /// The list of PartiQL statements representing the transaction to run.
    /// </summary>
    [JsonPropertyName("TransactStatements")]
    public required IReadOnlyList<ParameterizedStatement> TransactStatements
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Set this value to get remaining results, if NextToken was returned in the statement response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// Determines the level of detail about either provisioned or on-demand throughput consumption that is returned in the response. For more information, see TransactGetItems and TransactWriteItems.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnConsumedCapacity")]
    public ReturnConsumedCapacityExecuteTransactionInput? ReturnConsumedCapacity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExecuteTransactionInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransactStatements.ValueEquals(other.TransactStatements)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && ReturnConsumedCapacity.ValueEquals(other.ReturnConsumedCapacity)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransactStatements);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(ReturnConsumedCapacity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
