using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDecreaseReplicationFactor>))]
public sealed class XAmzTargetDecreaseReplicationFactor : OpenStringEnum<XAmzTargetDecreaseReplicationFactor>
{
    private XAmzTargetDecreaseReplicationFactor(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDecreaseReplicationFactor AmazonDaxv3DecreaseReplicationFactor = new(
        "AmazonDAXV3.DecreaseReplicationFactor");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3DecreaseReplicationFactor,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3DecreaseReplicationFactor => onAmazonDaxv3DecreaseReplicationFactor(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3DecreaseReplicationFactor, Action<string> otherwise)
    {
        if (this == AmazonDaxv3DecreaseReplicationFactor) onAmazonDaxv3DecreaseReplicationFactor();
        else otherwise(Value);
    }
}
