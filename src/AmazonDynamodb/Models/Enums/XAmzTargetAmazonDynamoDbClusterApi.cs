using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonDynamoDbClusterApi>))]
public sealed class XAmzTargetAmazonDynamoDbClusterApi : OpenStringEnum<XAmzTargetAmazonDynamoDbClusterApi>
{
    private XAmzTargetAmazonDynamoDbClusterApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonDynamoDbClusterApi AmazonDaxv3CreateCluster = new(
        "AmazonDAXV3.CreateCluster");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3CreateCluster, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3CreateCluster => onAmazonDaxv3CreateCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3CreateCluster, Action<string> otherwise)
    {
        if (this == AmazonDaxv3CreateCluster) onAmazonDaxv3CreateCluster();
        else otherwise(Value);
    }
}
