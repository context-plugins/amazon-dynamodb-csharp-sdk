using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLimits>))]
public sealed class XAmzTargetDescribeLimits : OpenStringEnum<XAmzTargetDescribeLimits>
{
    private XAmzTargetDescribeLimits(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLimits DynamoDb20120810DescribeLimits = new(
        "DynamoDB_20120810.DescribeLimits");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DescribeLimits, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810DescribeLimits => onDynamoDb20120810DescribeLimits(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DescribeLimits, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DescribeLimits) onDynamoDb20120810DescribeLimits();
        else otherwise(Value);
    }
}
