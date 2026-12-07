using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRestoreTableFromBackup>))]
public sealed class XAmzTargetRestoreTableFromBackup : OpenStringEnum<XAmzTargetRestoreTableFromBackup>
{
    private XAmzTargetRestoreTableFromBackup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRestoreTableFromBackup DynamoDb20120810RestoreTableFromBackup = new(
        "DynamoDB_20120810.RestoreTableFromBackup");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810RestoreTableFromBackup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810RestoreTableFromBackup => onDynamoDb20120810RestoreTableFromBackup(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810RestoreTableFromBackup, Action<string> otherwise)
    {
        if (this == DynamoDb20120810RestoreTableFromBackup) onDynamoDb20120810RestoreTableFromBackup();
        else otherwise(Value);
    }
}
