using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeStream>))]
public sealed class XAmzTargetDescribeStream : OpenStringEnum<XAmzTargetDescribeStream>
{
    private XAmzTargetDescribeStream(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeStream DynamoDbStreams20120810DescribeStream = new(
        "DynamoDBStreams_20120810.DescribeStream");

    public TResult Match<TResult>(Func<TResult> onDynamoDbStreams20120810DescribeStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDbStreams20120810DescribeStream => onDynamoDbStreams20120810DescribeStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDbStreams20120810DescribeStream, Action<string> otherwise)
    {
        if (this == DynamoDbStreams20120810DescribeStream) onDynamoDbStreams20120810DescribeStream();
        else otherwise(Value);
    }
}
