using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeContinuousBackups>))]
public sealed class XAmzTargetDescribeContinuousBackups : OpenStringEnum<XAmzTargetDescribeContinuousBackups>
{
    private XAmzTargetDescribeContinuousBackups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeContinuousBackups DynamoDb20120810DescribeContinuousBackups = new(
        "DynamoDB_20120810.DescribeContinuousBackups");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DescribeContinuousBackups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810DescribeContinuousBackups => onDynamoDb20120810DescribeContinuousBackups(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DescribeContinuousBackups, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DescribeContinuousBackups) onDynamoDb20120810DescribeContinuousBackups();
        else otherwise(Value);
    }
}
