using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonDynamoDbTablesApi>))]
public sealed class XAmzTargetAmazonDynamoDbTablesApi : OpenStringEnum<XAmzTargetAmazonDynamoDbTablesApi>
{
    private XAmzTargetAmazonDynamoDbTablesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonDynamoDbTablesApi DynamoDb20120810CreateTable = new(
        "DynamoDB_20120810.CreateTable");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810CreateTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810CreateTable => onDynamoDb20120810CreateTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810CreateTable, Action<string> otherwise)
    {
        if (this == DynamoDb20120810CreateTable) onDynamoDb20120810CreateTable();
        else otherwise(Value);
    }
}
