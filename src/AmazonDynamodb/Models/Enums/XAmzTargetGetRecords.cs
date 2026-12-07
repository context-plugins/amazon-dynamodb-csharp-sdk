using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetRecords>))]
public sealed class XAmzTargetGetRecords : OpenStringEnum<XAmzTargetGetRecords>
{
    private XAmzTargetGetRecords(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetRecords DynamoDbStreams20120810GetRecords = new(
        "DynamoDBStreams_20120810.GetRecords");

    public TResult Match<TResult>(Func<TResult> onDynamoDbStreams20120810GetRecords, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDbStreams20120810GetRecords => onDynamoDbStreams20120810GetRecords(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDbStreams20120810GetRecords, Action<string> otherwise)
    {
        if (this == DynamoDbStreams20120810GetRecords) onDynamoDbStreams20120810GetRecords();
        else otherwise(Value);
    }
}
