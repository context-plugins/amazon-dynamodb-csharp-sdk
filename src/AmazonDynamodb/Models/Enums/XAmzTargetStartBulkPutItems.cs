using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartBulkPutItems>))]
public sealed class XAmzTargetStartBulkPutItems : OpenStringEnum<XAmzTargetStartBulkPutItems>
{
    private XAmzTargetStartBulkPutItems(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartBulkPutItems DynamoDb20120810StartBulkPutItems = new(
        "DynamoDB_20120810.StartBulkPutItems");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810StartBulkPutItems, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810StartBulkPutItems => onDynamoDb20120810StartBulkPutItems(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810StartBulkPutItems, Action<string> otherwise)
    {
        if (this == DynamoDb20120810StartBulkPutItems) onDynamoDb20120810StartBulkPutItems();
        else otherwise(Value);
    }
}
