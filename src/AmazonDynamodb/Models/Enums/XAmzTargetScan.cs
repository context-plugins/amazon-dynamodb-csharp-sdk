using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetScan>))]
public sealed class XAmzTargetScan : OpenStringEnum<XAmzTargetScan>
{
    private XAmzTargetScan(string value) : base(value)
    {
    }

    public static readonly XAmzTargetScan DynamoDb20120810Scan = new("DynamoDB_20120810.Scan");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810Scan, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810Scan => onDynamoDb20120810Scan(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810Scan, Action<string> otherwise)
    {
        if (this == DynamoDb20120810Scan) onDynamoDb20120810Scan();
        else otherwise(Value);
    }
}
