using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonDynamoDbTtlApi>))]
public sealed class XAmzTargetAmazonDynamoDbTtlApi : OpenStringEnum<XAmzTargetAmazonDynamoDbTtlApi>
{
    private XAmzTargetAmazonDynamoDbTtlApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonDynamoDbTtlApi DynamoDb20120810DescribeTimeToLive = new(
        "DynamoDB_20120810.DescribeTimeToLive");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DescribeTimeToLive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810DescribeTimeToLive => onDynamoDb20120810DescribeTimeToLive(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DescribeTimeToLive, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DescribeTimeToLive) onDynamoDb20120810DescribeTimeToLive();
        else otherwise(Value);
    }
}
