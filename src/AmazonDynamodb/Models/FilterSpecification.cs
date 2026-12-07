using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record FilterSpecification
{
    /// <summary>
    /// A condition that filters which items are included in the export. This parameter uses the same syntax as FilterExpression in Query and Scan. If you don't provide KeyConditionExpression, this expression can also reference key attributes. If you don't specify this parameter, all items are included in the export.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterExpression")]
    public string? FilterExpression { get; init; }

    /// <summary>
    /// The attributes you want to retrieve for items included in the export. Separate attribute names in the expression with commas. If you don't specify this parameter, all attributes are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProjectionExpression")]
    public string? ProjectionExpression { get; init; }

    /// <summary>
    /// A condition expression that filters items by key values. The expression must test equality on a single partition key value and can optionally compare a sort key value. This parameter uses the same syntax as KeyConditionExpression in Query. When you provide this parameter, FilterExpression can only reference non-key attributes. If you don't specify this parameter, all items are eligible for export.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyConditionExpression")]
    public string? KeyConditionExpression { get; init; }

    /// <summary>
    /// One or more substitution tokens for attribute names in an expression. For more information, see Expression Attribute Names in the Amazon DynamoDB Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpressionAttributeNames")]
    public IReadOnlyDictionary<string, string>? ExpressionAttributeNames
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// One or more values that can be substituted in an expression. For more information, see Expression Attribute Values in the Amazon DynamoDB Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpressionAttributeValues")]
    public IReadOnlyDictionary<string, AttributeValue>? ExpressionAttributeValues
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FilterSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FilterExpression.ValueEquals(other.FilterExpression)
            && ProjectionExpression.ValueEquals(other.ProjectionExpression)
            && KeyConditionExpression.ValueEquals(other.KeyConditionExpression)
            && ExpressionAttributeNames.ValueEquals(other.ExpressionAttributeNames)
            && ExpressionAttributeValues.ValueEquals(other.ExpressionAttributeValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FilterExpression);
        hash.AddValue(ProjectionExpression);
        hash.AddValue(KeyConditionExpression);
        hash.AddValue(ExpressionAttributeNames);
        hash.AddValue(ExpressionAttributeValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
