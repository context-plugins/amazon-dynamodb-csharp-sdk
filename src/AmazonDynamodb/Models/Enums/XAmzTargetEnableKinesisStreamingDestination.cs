using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableKinesisStreamingDestination>))]
public sealed class XAmzTargetEnableKinesisStreamingDestination : OpenStringEnum<XAmzTargetEnableKinesisStreamingDestination>
{
    private XAmzTargetEnableKinesisStreamingDestination(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableKinesisStreamingDestination DynamoDb20120810EnableKinesisStreamingDestination = new(
        "DynamoDB_20120810.EnableKinesisStreamingDestination");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810EnableKinesisStreamingDestination,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DynamoDb20120810EnableKinesisStreamingDestination => onDynamoDb20120810EnableKinesisStreamingDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810EnableKinesisStreamingDestination, Action<string> otherwise)
    {
        if (this ==
            DynamoDb20120810EnableKinesisStreamingDestination) onDynamoDb20120810EnableKinesisStreamingDestination();
        else otherwise(Value);
    }
}
