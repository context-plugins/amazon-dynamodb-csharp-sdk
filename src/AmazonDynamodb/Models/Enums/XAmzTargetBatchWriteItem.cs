using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchWriteItem>))]
public sealed class XAmzTargetBatchWriteItem : OpenStringEnum<XAmzTargetBatchWriteItem>
{
    private XAmzTargetBatchWriteItem(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchWriteItem DynamoDb20120810BatchWriteItem = new(
        "DynamoDB_20120810.BatchWriteItem");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810BatchWriteItem, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810BatchWriteItem => onDynamoDb20120810BatchWriteItem(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810BatchWriteItem, Action<string> otherwise)
    {
        if (this == DynamoDb20120810BatchWriteItem) onDynamoDb20120810BatchWriteItem();
        else otherwise(Value);
    }
}
