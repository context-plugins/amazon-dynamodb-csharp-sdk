using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateSubnetGroup>))]
public sealed class XAmzTargetUpdateSubnetGroup : OpenStringEnum<XAmzTargetUpdateSubnetGroup>
{
    private XAmzTargetUpdateSubnetGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateSubnetGroup AmazonDaxv3UpdateSubnetGroup = new(
        "AmazonDAXV3.UpdateSubnetGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3UpdateSubnetGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3UpdateSubnetGroup => onAmazonDaxv3UpdateSubnetGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3UpdateSubnetGroup, Action<string> otherwise)
    {
        if (this == AmazonDaxv3UpdateSubnetGroup) onAmazonDaxv3UpdateSubnetGroup();
        else otherwise(Value);
    }
}
