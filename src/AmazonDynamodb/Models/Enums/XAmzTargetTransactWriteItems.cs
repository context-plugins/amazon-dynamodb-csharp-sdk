using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTransactWriteItems>))]
public sealed class XAmzTargetTransactWriteItems : OpenStringEnum<XAmzTargetTransactWriteItems>
{
    private XAmzTargetTransactWriteItems(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTransactWriteItems DynamoDb20120810TransactWriteItems = new(
        "DynamoDB_20120810.TransactWriteItems");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810TransactWriteItems,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810TransactWriteItems => onDynamoDb20120810TransactWriteItems(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810TransactWriteItems, Action<string> otherwise)
    {
        if (this == DynamoDb20120810TransactWriteItems) onDynamoDb20120810TransactWriteItems();
        else otherwise(Value);
    }
}
