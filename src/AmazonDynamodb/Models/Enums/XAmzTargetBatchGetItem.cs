using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchGetItem>))]
public sealed class XAmzTargetBatchGetItem : OpenStringEnum<XAmzTargetBatchGetItem>
{
    private XAmzTargetBatchGetItem(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchGetItem DynamoDb20120810BatchGetItem = new("DynamoDB_20120810.BatchGetItem");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810BatchGetItem, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810BatchGetItem => onDynamoDb20120810BatchGetItem(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810BatchGetItem, Action<string> otherwise)
    {
        if (this == DynamoDb20120810BatchGetItem) onDynamoDb20120810BatchGetItem();
        else otherwise(Value);
    }
}
