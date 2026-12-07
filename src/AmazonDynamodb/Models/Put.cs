using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record Put
{
    /// <summary>
    /// A map of attribute name to attribute values, representing the primary key of the item to be written by PutItem. All of the table's primary key attributes must be specified, and their data types must match those of the table's key schema. If any attributes are present in the item that are part of an index key schema for the table, their types must match the index key schema.
    /// </summary>
    [JsonPropertyName("Item")]
    public required IReadOnlyDictionary<string, AttributeValue> Item
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Name of the table in which to write the item. You can also provide the Amazon Resource Name (ARN) of the table in this parameter.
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
    /// Use ReturnValuesOnConditionCheckFailure to get the item attributes if the Put condition fails. For ReturnValuesOnConditionCheckFailure, the valid values are: NONE and ALL_OLD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnValuesOnConditionCheckFailure")]
    public ReturnValuesOnConditionCheckFailurePut? ReturnValuesOnConditionCheckFailure { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Put? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Item.ValueEquals(other.Item)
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
        hash.AddValue(Item);
        hash.AddValue(TableName);
        hash.AddValue(ConditionExpression);
        hash.AddValue(ExpressionAttributeNames);
        hash.AddValue(ExpressionAttributeValues);
        hash.AddValue(ReturnValuesOnConditionCheckFailure);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
