using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteTable>))]
public sealed class XAmzTargetDeleteTable : OpenStringEnum<XAmzTargetDeleteTable>
{
    private XAmzTargetDeleteTable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteTable DynamoDb20120810DeleteTable = new("DynamoDB_20120810.DeleteTable");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DeleteTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810DeleteTable => onDynamoDb20120810DeleteTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DeleteTable, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DeleteTable) onDynamoDb20120810DeleteTable();
        else otherwise(Value);
    }
}
