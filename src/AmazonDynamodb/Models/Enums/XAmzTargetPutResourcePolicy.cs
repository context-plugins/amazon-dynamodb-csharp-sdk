using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutResourcePolicy>))]
public sealed class XAmzTargetPutResourcePolicy : OpenStringEnum<XAmzTargetPutResourcePolicy>
{
    private XAmzTargetPutResourcePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutResourcePolicy DynamoDb20120810PutResourcePolicy = new(
        "DynamoDB_20120810.PutResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810PutResourcePolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810PutResourcePolicy => onDynamoDb20120810PutResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810PutResourcePolicy, Action<string> otherwise)
    {
        if (this == DynamoDb20120810PutResourcePolicy) onDynamoDb20120810PutResourcePolicy();
        else otherwise(Value);
    }
}
