using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonDynamoDbQueriesApi>))]
public sealed class XAmzTargetAmazonDynamoDbQueriesApi : OpenStringEnum<XAmzTargetAmazonDynamoDbQueriesApi>
{
    private XAmzTargetAmazonDynamoDbQueriesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonDynamoDbQueriesApi DynamoDb20120810ExecuteStatement = new(
        "DynamoDB_20120810.ExecuteStatement");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810ExecuteStatement, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810ExecuteStatement => onDynamoDb20120810ExecuteStatement(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810ExecuteStatement, Action<string> otherwise)
    {
        if (this == DynamoDb20120810ExecuteStatement) onDynamoDb20120810ExecuteStatement();
        else otherwise(Value);
    }
}
