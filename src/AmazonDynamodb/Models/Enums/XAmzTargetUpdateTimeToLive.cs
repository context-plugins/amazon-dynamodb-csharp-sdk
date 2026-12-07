using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateTimeToLive>))]
public sealed class XAmzTargetUpdateTimeToLive : OpenStringEnum<XAmzTargetUpdateTimeToLive>
{
    private XAmzTargetUpdateTimeToLive(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateTimeToLive DynamoDb20120810UpdateTimeToLive = new(
        "DynamoDB_20120810.UpdateTimeToLive");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810UpdateTimeToLive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810UpdateTimeToLive => onDynamoDb20120810UpdateTimeToLive(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810UpdateTimeToLive, Action<string> otherwise)
    {
        if (this == DynamoDb20120810UpdateTimeToLive) onDynamoDb20120810UpdateTimeToLive();
        else otherwise(Value);
    }
}
