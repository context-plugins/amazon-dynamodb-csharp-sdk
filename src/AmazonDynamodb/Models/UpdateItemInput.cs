using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record UpdateItemInput
{
    /// <summary>
    /// The name of the table containing the item to update. You can also provide the Amazon Resource Name (ARN) of the table in this parameter.
    /// </summary>
    [JsonPropertyName("TableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The primary key of the item to be updated. Each element consists of an attribute name and a value for that attribute. For the primary key, you must provide all of the attributes. For example, with a simple primary key, you only need to provide a value for the partition key. For a composite primary key, you must provide values for both the partition key and the sort key.
    /// </summary>
    [JsonPropertyName("Key")]
    public required IReadOnlyDictionary<string, AttributeValue> Key
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// This is a legacy parameter. Use UpdateExpression instead. For more information, see AttributeUpdates in the Amazon DynamoDB Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeUpdates")]
    public IReadOnlyDictionary<string, AttributeValueUpdate>? AttributeUpdates
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// This is a legacy parameter. Use ConditionExpression instead. For more information, see Expected in the Amazon DynamoDB Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Expected")]
    public IReadOnlyDictionary<string, ExpectedAttributeValue>? Expected
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// This is a legacy parameter. Use ConditionExpression instead. For more information, see ConditionalOperator in the Amazon DynamoDB Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConditionalOperator")]
    public ConditionalOperatorAmazonDynamoDbItemsApi? ConditionalOperator { get; init; }

    /// <summary>
    /// Use ReturnValues if you want to get the item attributes as they appear before or after they are successfully updated. For UpdateItem, the valid values are: NONE - If ReturnValues is not specified, or if its value is NONE, then nothing is returned. (This setting is the default for ReturnValues.) ALL_OLD - Returns all of the attributes of the item, as they appeared before the UpdateItem operation. UPDATED_OLD - Returns only the updated attributes, as they appeared before the UpdateItem operation. ALL_NEW - Returns all of the attributes of the item, as they appear after the UpdateItem operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnValues")]
    public ReturnValuesUpdateItemInput? ReturnValues { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnConsumedCapacity")]
    public ReturnConsumedCapacity? ReturnConsumedCapacity { get; init; }

    /// <summary>
    /// Determines whether item collection metrics are returned. If set to SIZE, the response includes statistics about item collections, if any, that were modified during the operation are returned in the response. If set to NONE (the default), no statistics are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnItemCollectionMetrics")]
    public ReturnItemCollectionMetrics? ReturnItemCollectionMetrics { get; init; }

    /// <summary>
    /// An expression that defines one or more attributes to be updated, the action to be performed on them, and new values for them. The following action values are available for UpdateExpression. SET - Adds one or more attributes and values to an item. If any of these attributes already exist, they are replaced by the new values. You can also use SET to add or subtract from an attribute that is of type Number. For example: SET myNum = myNum + :val SET supports the following functions: if_not_exists (path, operand) - if the item does not contain an attribute at the specified path, then if_not_exists
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateExpression")]
    public string? UpdateExpression { get; init; }

    /// <summary>
    /// A condition that must be satisfied in order for a conditional update to succeed. An expression can contain any of the following: Functions: attribute_exists | attribute_not_exists | attribute_type | contains | begins_with | size These function names are case-sensitive. Comparison operators: = | &lt;&gt; | | = | BETWEEN | IN Logical operators: AND | OR | NOT For more information about condition expressions, see Specifying Conditions in the Amazon DynamoDB Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConditionExpression")]
    public string? ConditionExpression { get; init; }

    /// <summary>
    /// One or more substitution tokens for attribute names in an expression. The following are some use cases for using ExpressionAttributeNames: To access an attribute whose name conflicts with a DynamoDB reserved word. To create a placeholder for repeating occurrences of an attribute name in an expression. To prevent special characters in an attribute name from being misinterpreted in an expression. Use the # character in an expression to dereference an attribute name. For example, consider the following attribute name: Percentile The name of this attribute conflicts with a reserved word, so it can
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpressionAttributeNames")]
    public IReadOnlyDictionary<string, string>? ExpressionAttributeNames
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// One or more values that can be substituted in an expression. Use the : (colon) character in an expression to dereference an attribute value. For example, suppose that you wanted to check whether the value of the ProductStatus attribute was one of the following: Available | Backordered | Discontinued You would first need to specify ExpressionAttributeValues as follows: { ":avail":{"S":"Available"}, ":back":{"S":"Backordered"}, ":disc":{"S":"Discontinued"} } You could then use these values in an expression, such as this: ProductStatus IN (:avail, :back, :disc) For more information on expression
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpressionAttributeValues")]
    public IReadOnlyDictionary<string, AttributeValue>? ExpressionAttributeValues
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// An optional parameter that returns the item attributes for an UpdateItem operation that failed a condition check. There is no additional cost associated with requesting a return value aside from the small network and processing overhead of receiving a larger response. No read capacity units are consumed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnValuesOnConditionCheckFailure")]
    public ReturnValuesOnConditionCheckFailureUpdateItemInput? ReturnValuesOnConditionCheckFailure { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateItemInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TableName.ValueEquals(other.TableName)
            && Key.ValueEquals(other.Key)
            && AttributeUpdates.ValueEquals(other.AttributeUpdates)
            && Expected.ValueEquals(other.Expected)
            && ConditionalOperator.ValueEquals(other.ConditionalOperator)
            && ReturnValues.ValueEquals(other.ReturnValues)
            && ReturnConsumedCapacity.ValueEquals(other.ReturnConsumedCapacity)
            && ReturnItemCollectionMetrics.ValueEquals(other.ReturnItemCollectionMetrics)
            && UpdateExpression.ValueEquals(other.UpdateExpression)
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
        hash.AddValue(TableName);
        hash.AddValue(Key);
        hash.AddValue(AttributeUpdates);
        hash.AddValue(Expected);
        hash.AddValue(ConditionalOperator);
        hash.AddValue(ReturnValues);
        hash.AddValue(ReturnConsumedCapacity);
        hash.AddValue(ReturnItemCollectionMetrics);
        hash.AddValue(UpdateExpression);
        hash.AddValue(ConditionExpression);
        hash.AddValue(ExpressionAttributeNames);
        hash.AddValue(ExpressionAttributeValues);
        hash.AddValue(ReturnValuesOnConditionCheckFailure);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
