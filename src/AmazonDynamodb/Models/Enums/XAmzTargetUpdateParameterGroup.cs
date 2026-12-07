using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateParameterGroup>))]
public sealed class XAmzTargetUpdateParameterGroup : OpenStringEnum<XAmzTargetUpdateParameterGroup>
{
    private XAmzTargetUpdateParameterGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateParameterGroup AmazonDaxv3UpdateParameterGroup = new(
        "AmazonDAXV3.UpdateParameterGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3UpdateParameterGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3UpdateParameterGroup => onAmazonDaxv3UpdateParameterGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3UpdateParameterGroup, Action<string> otherwise)
    {
        if (this == AmazonDaxv3UpdateParameterGroup) onAmazonDaxv3UpdateParameterGroup();
        else otherwise(Value);
    }
}
