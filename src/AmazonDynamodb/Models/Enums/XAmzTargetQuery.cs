using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetQuery>))]
public sealed class XAmzTargetQuery : OpenStringEnum<XAmzTargetQuery>
{
    private XAmzTargetQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetQuery DynamoDb20120810Query = new("DynamoDB_20120810.Query");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810Query, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810Query => onDynamoDb20120810Query(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810Query, Action<string> otherwise)
    {
        if (this == DynamoDb20120810Query) onDynamoDb20120810Query();
        else otherwise(Value);
    }
}
