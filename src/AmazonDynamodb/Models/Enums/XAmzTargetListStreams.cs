using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListStreams>))]
public sealed class XAmzTargetListStreams : OpenStringEnum<XAmzTargetListStreams>
{
    private XAmzTargetListStreams(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListStreams DynamoDbStreams20120810ListStreams = new(
        "DynamoDBStreams_20120810.ListStreams");

    public TResult Match<TResult>(Func<TResult> onDynamoDbStreams20120810ListStreams,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDbStreams20120810ListStreams => onDynamoDbStreams20120810ListStreams(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDbStreams20120810ListStreams, Action<string> otherwise)
    {
        if (this == DynamoDbStreams20120810ListStreams) onDynamoDbStreams20120810ListStreams();
        else otherwise(Value);
    }
}
