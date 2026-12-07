using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteSubnetGroup>))]
public sealed class XAmzTargetDeleteSubnetGroup : OpenStringEnum<XAmzTargetDeleteSubnetGroup>
{
    private XAmzTargetDeleteSubnetGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteSubnetGroup AmazonDaxv3DeleteSubnetGroup = new(
        "AmazonDAXV3.DeleteSubnetGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3DeleteSubnetGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3DeleteSubnetGroup => onAmazonDaxv3DeleteSubnetGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3DeleteSubnetGroup, Action<string> otherwise)
    {
        if (this == AmazonDaxv3DeleteSubnetGroup) onAmazonDaxv3DeleteSubnetGroup();
        else otherwise(Value);
    }
}
