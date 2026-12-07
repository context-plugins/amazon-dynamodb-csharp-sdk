using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListBackups>))]
public sealed class XAmzTargetListBackups : OpenStringEnum<XAmzTargetListBackups>
{
    private XAmzTargetListBackups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListBackups DynamoDb20120810ListBackups = new("DynamoDB_20120810.ListBackups");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810ListBackups, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810ListBackups => onDynamoDb20120810ListBackups(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810ListBackups, Action<string> otherwise)
    {
        if (this == DynamoDb20120810ListBackups) onDynamoDb20120810ListBackups();
        else otherwise(Value);
    }
}
