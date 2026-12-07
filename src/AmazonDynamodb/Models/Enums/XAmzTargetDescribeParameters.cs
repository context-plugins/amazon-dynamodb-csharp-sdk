using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeParameters>))]
public sealed class XAmzTargetDescribeParameters : OpenStringEnum<XAmzTargetDescribeParameters>
{
    private XAmzTargetDescribeParameters(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeParameters AmazonDaxv3DescribeParameters = new(
        "AmazonDAXV3.DescribeParameters");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3DescribeParameters, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3DescribeParameters => onAmazonDaxv3DescribeParameters(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3DescribeParameters, Action<string> otherwise)
    {
        if (this == AmazonDaxv3DescribeParameters) onAmazonDaxv3DescribeParameters();
        else otherwise(Value);
    }
}
