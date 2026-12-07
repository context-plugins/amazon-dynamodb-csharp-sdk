using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetShardIterator>))]
public sealed class XAmzTargetGetShardIterator : OpenStringEnum<XAmzTargetGetShardIterator>
{
    private XAmzTargetGetShardIterator(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetShardIterator DynamoDbStreams20120810GetShardIterator = new(
        "DynamoDBStreams_20120810.GetShardIterator");

    public TResult Match<TResult>(Func<TResult> onDynamoDbStreams20120810GetShardIterator,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDbStreams20120810GetShardIterator => onDynamoDbStreams20120810GetShardIterator(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDbStreams20120810GetShardIterator, Action<string> otherwise)
    {
        if (this == DynamoDbStreams20120810GetShardIterator) onDynamoDbStreams20120810GetShardIterator();
        else otherwise(Value);
    }
}
