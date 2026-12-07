using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonDynamoDbBatchApi>))]
public sealed class XAmzTargetAmazonDynamoDbBatchApi : OpenStringEnum<XAmzTargetAmazonDynamoDbBatchApi>
{
    private XAmzTargetAmazonDynamoDbBatchApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonDynamoDbBatchApi DynamoDb20120810BatchExecuteStatement = new(
        "DynamoDB_20120810.BatchExecuteStatement");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810BatchExecuteStatement,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810BatchExecuteStatement => onDynamoDb20120810BatchExecuteStatement(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810BatchExecuteStatement, Action<string> otherwise)
    {
        if (this == DynamoDb20120810BatchExecuteStatement) onDynamoDb20120810BatchExecuteStatement();
        else otherwise(Value);
    }
}
