using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateTable>))]
public sealed class XAmzTargetUpdateTable : OpenStringEnum<XAmzTargetUpdateTable>
{
    private XAmzTargetUpdateTable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateTable DynamoDb20120810UpdateTable = new("DynamoDB_20120810.UpdateTable");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810UpdateTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810UpdateTable => onDynamoDb20120810UpdateTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810UpdateTable, Action<string> otherwise)
    {
        if (this == DynamoDb20120810UpdateTable) onDynamoDb20120810UpdateTable();
        else otherwise(Value);
    }
}
