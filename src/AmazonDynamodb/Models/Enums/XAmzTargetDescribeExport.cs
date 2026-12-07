using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeExport>))]
public sealed class XAmzTargetDescribeExport : OpenStringEnum<XAmzTargetDescribeExport>
{
    private XAmzTargetDescribeExport(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeExport DynamoDb20120810DescribeExport = new(
        "DynamoDB_20120810.DescribeExport");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DescribeExport, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810DescribeExport => onDynamoDb20120810DescribeExport(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DescribeExport, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DescribeExport) onDynamoDb20120810DescribeExport();
        else otherwise(Value);
    }
}
