using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateKinesisStreamingDestination>))]
public sealed class XAmzTargetUpdateKinesisStreamingDestination : OpenStringEnum<XAmzTargetUpdateKinesisStreamingDestination>
{
    private XAmzTargetUpdateKinesisStreamingDestination(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateKinesisStreamingDestination DynamoDb20120810UpdateKinesisStreamingDestination = new(
        "DynamoDB_20120810.UpdateKinesisStreamingDestination");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810UpdateKinesisStreamingDestination,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DynamoDb20120810UpdateKinesisStreamingDestination => onDynamoDb20120810UpdateKinesisStreamingDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810UpdateKinesisStreamingDestination, Action<string> otherwise)
    {
        if (this ==
            DynamoDb20120810UpdateKinesisStreamingDestination) onDynamoDb20120810UpdateKinesisStreamingDestination();
        else otherwise(Value);
    }
}
