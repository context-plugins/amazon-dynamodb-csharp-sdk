using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEvents>))]
public sealed class XAmzTargetDescribeEvents : OpenStringEnum<XAmzTargetDescribeEvents>
{
    private XAmzTargetDescribeEvents(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEvents AmazonDaxv3DescribeEvents = new("AmazonDAXV3.DescribeEvents");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3DescribeEvents, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3DescribeEvents => onAmazonDaxv3DescribeEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3DescribeEvents, Action<string> otherwise)
    {
        if (this == AmazonDaxv3DescribeEvents) onAmazonDaxv3DescribeEvents();
        else otherwise(Value);
    }
}
