using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonDynamoDbGlobalTablesApi>))]
public sealed class XAmzTargetAmazonDynamoDbGlobalTablesApi : OpenStringEnum<XAmzTargetAmazonDynamoDbGlobalTablesApi>
{
    private XAmzTargetAmazonDynamoDbGlobalTablesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonDynamoDbGlobalTablesApi DynamoDb20120810CreateGlobalTable = new(
        "DynamoDB_20120810.CreateGlobalTable");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810CreateGlobalTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810CreateGlobalTable => onDynamoDb20120810CreateGlobalTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810CreateGlobalTable, Action<string> otherwise)
    {
        if (this == DynamoDb20120810CreateGlobalTable) onDynamoDb20120810CreateGlobalTable();
        else otherwise(Value);
    }
}
