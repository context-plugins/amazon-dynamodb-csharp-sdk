using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsOfResource>))]
public sealed class XAmzTargetListTagsOfResource : OpenStringEnum<XAmzTargetListTagsOfResource>
{
    private XAmzTargetListTagsOfResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsOfResource DynamoDb20120810ListTagsOfResource = new(
        "DynamoDB_20120810.ListTagsOfResource");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810ListTagsOfResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810ListTagsOfResource => onDynamoDb20120810ListTagsOfResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810ListTagsOfResource, Action<string> otherwise)
    {
        if (this == DynamoDb20120810ListTagsOfResource) onDynamoDb20120810ListTagsOfResource();
        else otherwise(Value);
    }
}
