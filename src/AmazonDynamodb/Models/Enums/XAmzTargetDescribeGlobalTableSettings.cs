using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeGlobalTableSettings>))]
public sealed class XAmzTargetDescribeGlobalTableSettings : OpenStringEnum<XAmzTargetDescribeGlobalTableSettings>
{
    private XAmzTargetDescribeGlobalTableSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeGlobalTableSettings DynamoDb20120810DescribeGlobalTableSettings = new(
        "DynamoDB_20120810.DescribeGlobalTableSettings");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DescribeGlobalTableSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DynamoDb20120810DescribeGlobalTableSettings => onDynamoDb20120810DescribeGlobalTableSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DescribeGlobalTableSettings, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DescribeGlobalTableSettings) onDynamoDb20120810DescribeGlobalTableSettings();
        else otherwise(Value);
    }
}
