using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateContinuousBackups>))]
public sealed class XAmzTargetUpdateContinuousBackups : OpenStringEnum<XAmzTargetUpdateContinuousBackups>
{
    private XAmzTargetUpdateContinuousBackups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateContinuousBackups DynamoDb20120810UpdateContinuousBackups = new(
        "DynamoDB_20120810.UpdateContinuousBackups");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810UpdateContinuousBackups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810UpdateContinuousBackups => onDynamoDb20120810UpdateContinuousBackups(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810UpdateContinuousBackups, Action<string> otherwise)
    {
        if (this == DynamoDb20120810UpdateContinuousBackups) onDynamoDb20120810UpdateContinuousBackups();
        else otherwise(Value);
    }
}
