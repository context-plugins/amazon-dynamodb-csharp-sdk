using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeBackup>))]
public sealed class XAmzTargetDescribeBackup : OpenStringEnum<XAmzTargetDescribeBackup>
{
    private XAmzTargetDescribeBackup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeBackup DynamoDb20120810DescribeBackup = new(
        "DynamoDB_20120810.DescribeBackup");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DescribeBackup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810DescribeBackup => onDynamoDb20120810DescribeBackup(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DescribeBackup, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DescribeBackup) onDynamoDb20120810DescribeBackup();
        else otherwise(Value);
    }
}
