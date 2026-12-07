using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetExecuteTransaction>))]
public sealed class XAmzTargetExecuteTransaction : OpenStringEnum<XAmzTargetExecuteTransaction>
{
    private XAmzTargetExecuteTransaction(string value) : base(value)
    {
    }

    public static readonly XAmzTargetExecuteTransaction DynamoDb20120810ExecuteTransaction = new(
        "DynamoDB_20120810.ExecuteTransaction");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810ExecuteTransaction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810ExecuteTransaction => onDynamoDb20120810ExecuteTransaction(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810ExecuteTransaction, Action<string> otherwise)
    {
        if (this == DynamoDb20120810ExecuteTransaction) onDynamoDb20120810ExecuteTransaction();
        else otherwise(Value);
    }
}
