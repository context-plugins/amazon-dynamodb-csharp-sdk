using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource DynamoDb20120810TagResource = new("DynamoDB_20120810.TagResource");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810TagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810TagResource => onDynamoDb20120810TagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810TagResource, Action<string> otherwise)
    {
        if (this == DynamoDb20120810TagResource) onDynamoDb20120810TagResource();
        else otherwise(Value);
    }
}
