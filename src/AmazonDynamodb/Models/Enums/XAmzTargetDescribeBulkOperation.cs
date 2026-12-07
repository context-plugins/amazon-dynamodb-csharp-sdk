using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeBulkOperation>))]
public sealed class XAmzTargetDescribeBulkOperation : OpenStringEnum<XAmzTargetDescribeBulkOperation>
{
    private XAmzTargetDescribeBulkOperation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeBulkOperation DynamoDb20120810DescribeBulkOperation = new(
        "DynamoDB_20120810.DescribeBulkOperation");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DescribeBulkOperation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810DescribeBulkOperation => onDynamoDb20120810DescribeBulkOperation(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DescribeBulkOperation, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DescribeBulkOperation) onDynamoDb20120810DescribeBulkOperation();
        else otherwise(Value);
    }
}
