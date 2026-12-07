using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record Get
{
    /// <summary>
    /// A map of attribute names to AttributeValue objects that specifies the primary key of the item to retrieve.
    /// </summary>
    [JsonPropertyName("Key")]
    public required IReadOnlyDictionary<string, AttributeValue> Key
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The name of the table from which to retrieve the specified item. You can also provide the Amazon Resource Name (ARN) of the table in this parameter.
    /// </summary>
    [JsonPropertyName("TableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A string that identifies one or more attributes of the specified item to retrieve from the table. The attributes in the expression must be separated by commas. If no attribute names are specified, then all attributes of the specified item are returned. If any of the requested attributes are not found, they do not appear in the result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProjectionExpression")]
    public string? ProjectionExpression { get; init; }

    /// <summary>
    /// One or more substitution tokens for attribute names in the ProjectionExpression parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpressionAttributeNames")]
    public IReadOnlyDictionary<string, string>? ExpressionAttributeNames
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Get? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Key.ValueEquals(other.Key)
            && TableName.ValueEquals(other.TableName)
            && ProjectionExpression.ValueEquals(other.ProjectionExpression)
            && ExpressionAttributeNames.ValueEquals(other.ExpressionAttributeNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Key);
        hash.AddValue(TableName);
        hash.AddValue(ProjectionExpression);
        hash.AddValue(ExpressionAttributeNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
