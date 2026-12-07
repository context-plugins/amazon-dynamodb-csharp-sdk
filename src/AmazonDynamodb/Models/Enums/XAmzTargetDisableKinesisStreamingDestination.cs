using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisableKinesisStreamingDestination>))]
public sealed class XAmzTargetDisableKinesisStreamingDestination : OpenStringEnum<XAmzTargetDisableKinesisStreamingDestination>
{
    private XAmzTargetDisableKinesisStreamingDestination(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisableKinesisStreamingDestination DynamoDb20120810DisableKinesisStreamingDestination = new(
        "DynamoDB_20120810.DisableKinesisStreamingDestination");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DisableKinesisStreamingDestination,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DynamoDb20120810DisableKinesisStreamingDestination => onDynamoDb20120810DisableKinesisStreamingDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DisableKinesisStreamingDestination, Action<string> otherwise)
    {
        if (this ==
            DynamoDb20120810DisableKinesisStreamingDestination) onDynamoDb20120810DisableKinesisStreamingDestination();
        else otherwise(Value);
    }
}
