using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutItem>))]
public sealed class XAmzTargetPutItem : OpenStringEnum<XAmzTargetPutItem>
{
    private XAmzTargetPutItem(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutItem DynamoDb20120810PutItem = new("DynamoDB_20120810.PutItem");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810PutItem, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810PutItem => onDynamoDb20120810PutItem(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810PutItem, Action<string> otherwise)
    {
        if (this == DynamoDb20120810PutItem) onDynamoDb20120810PutItem();
        else otherwise(Value);
    }
}
