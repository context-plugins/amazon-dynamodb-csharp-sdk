using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDefaultParameters>))]
public sealed class XAmzTargetDescribeDefaultParameters : OpenStringEnum<XAmzTargetDescribeDefaultParameters>
{
    private XAmzTargetDescribeDefaultParameters(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDefaultParameters AmazonDaxv3DescribeDefaultParameters = new(
        "AmazonDAXV3.DescribeDefaultParameters");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3DescribeDefaultParameters,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3DescribeDefaultParameters => onAmazonDaxv3DescribeDefaultParameters(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3DescribeDefaultParameters, Action<string> otherwise)
    {
        if (this == AmazonDaxv3DescribeDefaultParameters) onAmazonDaxv3DescribeDefaultParameters();
        else otherwise(Value);
    }
}
