using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteItem>))]
public sealed class XAmzTargetDeleteItem : OpenStringEnum<XAmzTargetDeleteItem>
{
    private XAmzTargetDeleteItem(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteItem DynamoDb20120810DeleteItem = new("DynamoDB_20120810.DeleteItem");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DeleteItem, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810DeleteItem => onDynamoDb20120810DeleteItem(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DeleteItem, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DeleteItem) onDynamoDb20120810DeleteItem();
        else otherwise(Value);
    }
}
