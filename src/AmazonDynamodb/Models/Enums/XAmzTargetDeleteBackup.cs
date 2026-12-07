using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteBackup>))]
public sealed class XAmzTargetDeleteBackup : OpenStringEnum<XAmzTargetDeleteBackup>
{
    private XAmzTargetDeleteBackup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteBackup DynamoDb20120810DeleteBackup = new("DynamoDB_20120810.DeleteBackup");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DeleteBackup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810DeleteBackup => onDynamoDb20120810DeleteBackup(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DeleteBackup, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DeleteBackup) onDynamoDb20120810DeleteBackup();
        else otherwise(Value);
    }
}
