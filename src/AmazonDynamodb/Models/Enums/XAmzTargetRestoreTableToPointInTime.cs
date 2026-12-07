using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRestoreTableToPointInTime>))]
public sealed class XAmzTargetRestoreTableToPointInTime : OpenStringEnum<XAmzTargetRestoreTableToPointInTime>
{
    private XAmzTargetRestoreTableToPointInTime(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRestoreTableToPointInTime DynamoDb20120810RestoreTableToPointInTime = new(
        "DynamoDB_20120810.RestoreTableToPointInTime");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810RestoreTableToPointInTime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810RestoreTableToPointInTime => onDynamoDb20120810RestoreTableToPointInTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810RestoreTableToPointInTime, Action<string> otherwise)
    {
        if (this == DynamoDb20120810RestoreTableToPointInTime) onDynamoDb20120810RestoreTableToPointInTime();
        else otherwise(Value);
    }
}
