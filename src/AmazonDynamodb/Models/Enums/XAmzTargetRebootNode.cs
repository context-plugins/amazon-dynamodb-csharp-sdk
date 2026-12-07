using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRebootNode>))]
public sealed class XAmzTargetRebootNode : OpenStringEnum<XAmzTargetRebootNode>
{
    private XAmzTargetRebootNode(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRebootNode AmazonDaxv3RebootNode = new("AmazonDAXV3.RebootNode");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3RebootNode, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3RebootNode => onAmazonDaxv3RebootNode(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3RebootNode, Action<string> otherwise)
    {
        if (this == AmazonDaxv3RebootNode) onAmazonDaxv3RebootNode();
        else otherwise(Value);
    }
}
