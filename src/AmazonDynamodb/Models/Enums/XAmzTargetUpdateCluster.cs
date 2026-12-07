using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateCluster>))]
public sealed class XAmzTargetUpdateCluster : OpenStringEnum<XAmzTargetUpdateCluster>
{
    private XAmzTargetUpdateCluster(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateCluster AmazonDaxv3UpdateCluster = new("AmazonDAXV3.UpdateCluster");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3UpdateCluster, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3UpdateCluster => onAmazonDaxv3UpdateCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3UpdateCluster, Action<string> otherwise)
    {
        if (this == AmazonDaxv3UpdateCluster) onAmazonDaxv3UpdateCluster();
        else otherwise(Value);
    }
}
