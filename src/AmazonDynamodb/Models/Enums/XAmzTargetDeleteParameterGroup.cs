using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteParameterGroup>))]
public sealed class XAmzTargetDeleteParameterGroup : OpenStringEnum<XAmzTargetDeleteParameterGroup>
{
    private XAmzTargetDeleteParameterGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteParameterGroup AmazonDaxv3DeleteParameterGroup = new(
        "AmazonDAXV3.DeleteParameterGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3DeleteParameterGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3DeleteParameterGroup => onAmazonDaxv3DeleteParameterGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3DeleteParameterGroup, Action<string> otherwise)
    {
        if (this == AmazonDaxv3DeleteParameterGroup) onAmazonDaxv3DeleteParameterGroup();
        else otherwise(Value);
    }
}
