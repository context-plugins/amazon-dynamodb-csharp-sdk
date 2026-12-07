using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListExports>))]
public sealed class XAmzTargetListExports : OpenStringEnum<XAmzTargetListExports>
{
    private XAmzTargetListExports(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListExports DynamoDb20120810ListExports = new("DynamoDB_20120810.ListExports");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810ListExports, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810ListExports => onDynamoDb20120810ListExports(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810ListExports, Action<string> otherwise)
    {
        if (this == DynamoDb20120810ListExports) onDynamoDb20120810ListExports();
        else otherwise(Value);
    }
}
