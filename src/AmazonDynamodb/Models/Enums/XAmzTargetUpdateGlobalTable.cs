using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateGlobalTable>))]
public sealed class XAmzTargetUpdateGlobalTable : OpenStringEnum<XAmzTargetUpdateGlobalTable>
{
    private XAmzTargetUpdateGlobalTable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateGlobalTable DynamoDb20120810UpdateGlobalTable = new(
        "DynamoDB_20120810.UpdateGlobalTable");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810UpdateGlobalTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810UpdateGlobalTable => onDynamoDb20120810UpdateGlobalTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810UpdateGlobalTable, Action<string> otherwise)
    {
        if (this == DynamoDb20120810UpdateGlobalTable) onDynamoDb20120810UpdateGlobalTable();
        else otherwise(Value);
    }
}
