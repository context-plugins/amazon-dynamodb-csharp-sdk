using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListBulkOperations>))]
public sealed class XAmzTargetListBulkOperations : OpenStringEnum<XAmzTargetListBulkOperations>
{
    private XAmzTargetListBulkOperations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListBulkOperations DynamoDb20120810ListBulkOperations = new(
        "DynamoDB_20120810.ListBulkOperations");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810ListBulkOperations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810ListBulkOperations => onDynamoDb20120810ListBulkOperations(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810ListBulkOperations, Action<string> otherwise)
    {
        if (this == DynamoDb20120810ListBulkOperations) onDynamoDb20120810ListBulkOperations();
        else otherwise(Value);
    }
}
