using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeClusters>))]
public sealed class XAmzTargetDescribeClusters : OpenStringEnum<XAmzTargetDescribeClusters>
{
    private XAmzTargetDescribeClusters(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeClusters AmazonDaxv3DescribeClusters = new("AmazonDAXV3.DescribeClusters");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3DescribeClusters, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3DescribeClusters => onAmazonDaxv3DescribeClusters(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3DescribeClusters, Action<string> otherwise)
    {
        if (this == AmazonDaxv3DescribeClusters) onAmazonDaxv3DescribeClusters();
        else otherwise(Value);
    }
}
