using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonDynamoDbBulkOperationApi>))]
public sealed class XAmzTargetAmazonDynamoDbBulkOperationApi : OpenStringEnum<XAmzTargetAmazonDynamoDbBulkOperationApi>
{
    private XAmzTargetAmazonDynamoDbBulkOperationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonDynamoDbBulkOperationApi DynamoDb20120810CancelBulkOperation = new(
        "DynamoDB_20120810.CancelBulkOperation");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810CancelBulkOperation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810CancelBulkOperation => onDynamoDb20120810CancelBulkOperation(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810CancelBulkOperation, Action<string> otherwise)
    {
        if (this == DynamoDb20120810CancelBulkOperation) onDynamoDb20120810CancelBulkOperation();
        else otherwise(Value);
    }
}
