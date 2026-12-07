using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTransactGetItems>))]
public sealed class XAmzTargetTransactGetItems : OpenStringEnum<XAmzTargetTransactGetItems>
{
    private XAmzTargetTransactGetItems(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTransactGetItems DynamoDb20120810TransactGetItems = new(
        "DynamoDB_20120810.TransactGetItems");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810TransactGetItems, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810TransactGetItems => onDynamoDb20120810TransactGetItems(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810TransactGetItems, Action<string> otherwise)
    {
        if (this == DynamoDb20120810TransactGetItems) onDynamoDb20120810TransactGetItems();
        else otherwise(Value);
    }
}
