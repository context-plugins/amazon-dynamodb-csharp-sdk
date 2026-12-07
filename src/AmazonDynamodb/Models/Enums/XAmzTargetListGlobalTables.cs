using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListGlobalTables>))]
public sealed class XAmzTargetListGlobalTables : OpenStringEnum<XAmzTargetListGlobalTables>
{
    private XAmzTargetListGlobalTables(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListGlobalTables DynamoDb20120810ListGlobalTables = new(
        "DynamoDB_20120810.ListGlobalTables");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810ListGlobalTables, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810ListGlobalTables => onDynamoDb20120810ListGlobalTables(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810ListGlobalTables, Action<string> otherwise)
    {
        if (this == DynamoDb20120810ListGlobalTables) onDynamoDb20120810ListGlobalTables();
        else otherwise(Value);
    }
}
