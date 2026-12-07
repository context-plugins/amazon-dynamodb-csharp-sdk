using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTables>))]
public sealed class XAmzTargetListTables : OpenStringEnum<XAmzTargetListTables>
{
    private XAmzTargetListTables(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTables DynamoDb20120810ListTables = new("DynamoDB_20120810.ListTables");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810ListTables, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810ListTables => onDynamoDb20120810ListTables(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810ListTables, Action<string> otherwise)
    {
        if (this == DynamoDb20120810ListTables) onDynamoDb20120810ListTables();
        else otherwise(Value);
    }
}
