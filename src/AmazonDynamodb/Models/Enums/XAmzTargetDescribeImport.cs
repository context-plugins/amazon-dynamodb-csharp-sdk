using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeImport>))]
public sealed class XAmzTargetDescribeImport : OpenStringEnum<XAmzTargetDescribeImport>
{
    private XAmzTargetDescribeImport(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeImport DynamoDb20120810DescribeImport = new(
        "DynamoDB_20120810.DescribeImport");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DescribeImport, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810DescribeImport => onDynamoDb20120810DescribeImport(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DescribeImport, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DescribeImport) onDynamoDb20120810DescribeImport();
        else otherwise(Value);
    }
}
