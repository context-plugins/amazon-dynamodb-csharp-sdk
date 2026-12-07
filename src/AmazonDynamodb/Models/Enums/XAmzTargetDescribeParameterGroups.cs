using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeParameterGroups>))]
public sealed class XAmzTargetDescribeParameterGroups : OpenStringEnum<XAmzTargetDescribeParameterGroups>
{
    private XAmzTargetDescribeParameterGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeParameterGroups AmazonDaxv3DescribeParameterGroups = new(
        "AmazonDAXV3.DescribeParameterGroups");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3DescribeParameterGroups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3DescribeParameterGroups => onAmazonDaxv3DescribeParameterGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3DescribeParameterGroups, Action<string> otherwise)
    {
        if (this == AmazonDaxv3DescribeParameterGroups) onAmazonDaxv3DescribeParameterGroups();
        else otherwise(Value);
    }
}
