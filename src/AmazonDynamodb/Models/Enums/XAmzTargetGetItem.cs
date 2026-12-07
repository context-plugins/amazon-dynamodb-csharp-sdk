using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetItem>))]
public sealed class XAmzTargetGetItem : OpenStringEnum<XAmzTargetGetItem>
{
    private XAmzTargetGetItem(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetItem DynamoDb20120810GetItem = new("DynamoDB_20120810.GetItem");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810GetItem, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810GetItem => onDynamoDb20120810GetItem(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810GetItem, Action<string> otherwise)
    {
        if (this == DynamoDb20120810GetItem) onDynamoDb20120810GetItem();
        else otherwise(Value);
    }
}
