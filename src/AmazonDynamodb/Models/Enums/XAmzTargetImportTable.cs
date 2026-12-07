using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetImportTable>))]
public sealed class XAmzTargetImportTable : OpenStringEnum<XAmzTargetImportTable>
{
    private XAmzTargetImportTable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetImportTable DynamoDb20120810ImportTable = new("DynamoDB_20120810.ImportTable");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810ImportTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810ImportTable => onDynamoDb20120810ImportTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810ImportTable, Action<string> otherwise)
    {
        if (this == DynamoDb20120810ImportTable) onDynamoDb20120810ImportTable();
        else otherwise(Value);
    }
}
