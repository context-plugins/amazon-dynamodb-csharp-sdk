using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEndpoints>))]
public sealed class XAmzTargetDescribeEndpoints : OpenStringEnum<XAmzTargetDescribeEndpoints>
{
    private XAmzTargetDescribeEndpoints(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEndpoints DynamoDb20120810DescribeEndpoints = new(
        "DynamoDB_20120810.DescribeEndpoints");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DescribeEndpoints, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810DescribeEndpoints => onDynamoDb20120810DescribeEndpoints(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DescribeEndpoints, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DescribeEndpoints) onDynamoDb20120810DescribeEndpoints();
        else otherwise(Value);
    }
}
