using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonDynamoDbSubnetGroupApi>))]
public sealed class XAmzTargetAmazonDynamoDbSubnetGroupApi : OpenStringEnum<XAmzTargetAmazonDynamoDbSubnetGroupApi>
{
    private XAmzTargetAmazonDynamoDbSubnetGroupApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonDynamoDbSubnetGroupApi AmazonDaxv3CreateSubnetGroup = new(
        "AmazonDAXV3.CreateSubnetGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3CreateSubnetGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3CreateSubnetGroup => onAmazonDaxv3CreateSubnetGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3CreateSubnetGroup, Action<string> otherwise)
    {
        if (this == AmazonDaxv3CreateSubnetGroup) onAmazonDaxv3CreateSubnetGroup();
        else otherwise(Value);
    }
}
