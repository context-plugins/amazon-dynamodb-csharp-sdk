using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetIncreaseReplicationFactor>))]
public sealed class XAmzTargetIncreaseReplicationFactor : OpenStringEnum<XAmzTargetIncreaseReplicationFactor>
{
    private XAmzTargetIncreaseReplicationFactor(string value) : base(value)
    {
    }

    public static readonly XAmzTargetIncreaseReplicationFactor AmazonDaxv3IncreaseReplicationFactor = new(
        "AmazonDAXV3.IncreaseReplicationFactor");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3IncreaseReplicationFactor,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3IncreaseReplicationFactor => onAmazonDaxv3IncreaseReplicationFactor(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3IncreaseReplicationFactor, Action<string> otherwise)
    {
        if (this == AmazonDaxv3IncreaseReplicationFactor) onAmazonDaxv3IncreaseReplicationFactor();
        else otherwise(Value);
    }
}
