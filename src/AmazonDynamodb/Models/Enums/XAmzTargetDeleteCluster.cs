using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCluster>))]
public sealed class XAmzTargetDeleteCluster : OpenStringEnum<XAmzTargetDeleteCluster>
{
    private XAmzTargetDeleteCluster(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCluster AmazonDaxv3DeleteCluster = new("AmazonDAXV3.DeleteCluster");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3DeleteCluster, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3DeleteCluster => onAmazonDaxv3DeleteCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3DeleteCluster, Action<string> otherwise)
    {
        if (this == AmazonDaxv3DeleteCluster) onAmazonDaxv3DeleteCluster();
        else otherwise(Value);
    }
}
