using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeGlobalTable>))]
public sealed class XAmzTargetDescribeGlobalTable : OpenStringEnum<XAmzTargetDescribeGlobalTable>
{
    private XAmzTargetDescribeGlobalTable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeGlobalTable DynamoDb20120810DescribeGlobalTable = new(
        "DynamoDB_20120810.DescribeGlobalTable");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DescribeGlobalTable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810DescribeGlobalTable => onDynamoDb20120810DescribeGlobalTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DescribeGlobalTable, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DescribeGlobalTable) onDynamoDb20120810DescribeGlobalTable();
        else otherwise(Value);
    }
}
