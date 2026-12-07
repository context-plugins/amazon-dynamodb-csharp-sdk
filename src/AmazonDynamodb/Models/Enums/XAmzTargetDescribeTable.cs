using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTable>))]
public sealed class XAmzTargetDescribeTable : OpenStringEnum<XAmzTargetDescribeTable>
{
    private XAmzTargetDescribeTable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTable DynamoDb20120810DescribeTable = new(
        "DynamoDB_20120810.DescribeTable");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DescribeTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810DescribeTable => onDynamoDb20120810DescribeTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DescribeTable, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DescribeTable) onDynamoDb20120810DescribeTable();
        else otherwise(Value);
    }
}
