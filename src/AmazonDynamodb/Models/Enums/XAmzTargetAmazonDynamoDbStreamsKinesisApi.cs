using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonDynamoDbStreamsKinesisApi>))]
public sealed class XAmzTargetAmazonDynamoDbStreamsKinesisApi : OpenStringEnum<XAmzTargetAmazonDynamoDbStreamsKinesisApi>
{
    private XAmzTargetAmazonDynamoDbStreamsKinesisApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonDynamoDbStreamsKinesisApi DynamoDb20120810DescribeKinesisStreamingDestination = new(
        "DynamoDB_20120810.DescribeKinesisStreamingDestination");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DescribeKinesisStreamingDestination,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DynamoDb20120810DescribeKinesisStreamingDestination => onDynamoDb20120810DescribeKinesisStreamingDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DescribeKinesisStreamingDestination, Action<string> otherwise)
    {
        if (this ==
            DynamoDb20120810DescribeKinesisStreamingDestination) onDynamoDb20120810DescribeKinesisStreamingDestination();
        else otherwise(Value);
    }
}
