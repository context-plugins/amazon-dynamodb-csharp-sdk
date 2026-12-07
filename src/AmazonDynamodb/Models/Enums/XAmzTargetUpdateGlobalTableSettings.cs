using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateGlobalTableSettings>))]
public sealed class XAmzTargetUpdateGlobalTableSettings : OpenStringEnum<XAmzTargetUpdateGlobalTableSettings>
{
    private XAmzTargetUpdateGlobalTableSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateGlobalTableSettings DynamoDb20120810UpdateGlobalTableSettings = new(
        "DynamoDB_20120810.UpdateGlobalTableSettings");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810UpdateGlobalTableSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810UpdateGlobalTableSettings => onDynamoDb20120810UpdateGlobalTableSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810UpdateGlobalTableSettings, Action<string> otherwise)
    {
        if (this == DynamoDb20120810UpdateGlobalTableSettings) onDynamoDb20120810UpdateGlobalTableSettings();
        else otherwise(Value);
    }
}
