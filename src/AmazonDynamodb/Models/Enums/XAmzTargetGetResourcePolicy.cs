using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetResourcePolicy>))]
public sealed class XAmzTargetGetResourcePolicy : OpenStringEnum<XAmzTargetGetResourcePolicy>
{
    private XAmzTargetGetResourcePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetResourcePolicy DynamoDb20120810GetResourcePolicy = new(
        "DynamoDB_20120810.GetResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810GetResourcePolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810GetResourcePolicy => onDynamoDb20120810GetResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810GetResourcePolicy, Action<string> otherwise)
    {
        if (this == DynamoDb20120810GetResourcePolicy) onDynamoDb20120810GetResourcePolicy();
        else otherwise(Value);
    }
}
