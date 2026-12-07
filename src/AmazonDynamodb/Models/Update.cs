using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record Update
{
    /// <summary>
    /// The primary key of the item to be updated. Each element consists of an attribute name and a value for that attribute.
    /// </summary>
    [JsonPropertyName("Key")]
    public required IReadOnlyDictionary<string, AttributeValue> Key
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// An expression that defines one or more attributes to be updated, the action to be performed on them, and new value(s) for them.
    /// </summary>
    [JsonPropertyName("UpdateExpression")]
    public required string UpdateExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Name of the table for the UpdateItem request. You can also provide the Amazon Resource Name (ARN) of the table in this parameter.
    /// </summary>
    [JsonPropertyName("TableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A condition that must be satisfied in order for a conditional update to succeed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConditionExpression")]
    public string? ConditionExpression { get; init; }

    /// <summary>
    /// One or more substitution tokens for attribute names in an expression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpressionAttributeNames")]
    public IReadOnlyDictionary<string, string>? ExpressionAttributeNames
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// One or more values that can be substituted in an expression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpressionAttributeValues")]
    public IReadOnlyDictionary<string, AttributeValue>? ExpressionAttributeValues
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Use ReturnValuesOnConditionCheckFailure to get the item attributes if the Update condition fails. For ReturnValuesOnConditionCheckFailure, the valid values are: NONE and ALL_OLD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnValuesOnConditionCheckFailure")]
    public ReturnValuesOnConditionCheckFailureUpdate? ReturnValuesOnConditionCheckFailure { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Update? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Key.ValueEquals(other.Key)
            && UpdateExpression.ValueEquals(other.UpdateExpression)
            && TableName.ValueEquals(other.TableName)
            && ConditionExpression.ValueEquals(other.ConditionExpression)
            && ExpressionAttributeNames.ValueEquals(other.ExpressionAttributeNames)
            && ExpressionAttributeValues.ValueEquals(other.ExpressionAttributeValues)
            && ReturnValuesOnConditionCheckFailure.ValueEquals(other.ReturnValuesOnConditionCheckFailure)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Key);
        hash.AddValue(UpdateExpression);
        hash.AddValue(TableName);
        hash.AddValue(ConditionExpression);
        hash.AddValue(ExpressionAttributeNames);
        hash.AddValue(ExpressionAttributeValues);
        hash.AddValue(ReturnValuesOnConditionCheckFailure);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
