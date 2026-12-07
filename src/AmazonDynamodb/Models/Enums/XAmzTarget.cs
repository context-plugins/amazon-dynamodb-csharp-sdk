using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget DynamoDb20120810CreateBackup = new("DynamoDB_20120810.CreateBackup");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810CreateBackup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810CreateBackup => onDynamoDb20120810CreateBackup(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810CreateBackup, Action<string> otherwise)
    {
        if (this == DynamoDb20120810CreateBackup) onDynamoDb20120810CreateBackup();
        else otherwise(Value);
    }
}
