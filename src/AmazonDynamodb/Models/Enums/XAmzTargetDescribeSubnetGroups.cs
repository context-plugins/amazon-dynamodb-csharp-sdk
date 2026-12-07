using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeSubnetGroups>))]
public sealed class XAmzTargetDescribeSubnetGroups : OpenStringEnum<XAmzTargetDescribeSubnetGroups>
{
    private XAmzTargetDescribeSubnetGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeSubnetGroups AmazonDaxv3DescribeSubnetGroups = new(
        "AmazonDAXV3.DescribeSubnetGroups");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3DescribeSubnetGroups, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3DescribeSubnetGroups => onAmazonDaxv3DescribeSubnetGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3DescribeSubnetGroups, Action<string> otherwise)
    {
        if (this == AmazonDaxv3DescribeSubnetGroups) onAmazonDaxv3DescribeSubnetGroups();
        else otherwise(Value);
    }
}
