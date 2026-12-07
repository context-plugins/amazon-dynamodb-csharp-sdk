using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateItem>))]
public sealed class XAmzTargetUpdateItem : OpenStringEnum<XAmzTargetUpdateItem>
{
    private XAmzTargetUpdateItem(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateItem DynamoDb20120810UpdateItem = new("DynamoDB_20120810.UpdateItem");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810UpdateItem, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810UpdateItem => onDynamoDb20120810UpdateItem(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810UpdateItem, Action<string> otherwise)
    {
        if (this == DynamoDb20120810UpdateItem) onDynamoDb20120810UpdateItem();
        else otherwise(Value);
    }
}
