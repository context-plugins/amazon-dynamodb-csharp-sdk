using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource DynamoDb20120810UntagResource = new(
        "DynamoDB_20120810.UntagResource");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810UntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810UntagResource => onDynamoDb20120810UntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810UntagResource, Action<string> otherwise)
    {
        if (this == DynamoDb20120810UntagResource) onDynamoDb20120810UntagResource();
        else otherwise(Value);
    }
}
