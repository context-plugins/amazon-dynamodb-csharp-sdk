using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonDynamoDbParameterGroupApi>))]
public sealed class XAmzTargetAmazonDynamoDbParameterGroupApi : OpenStringEnum<XAmzTargetAmazonDynamoDbParameterGroupApi>
{
    private XAmzTargetAmazonDynamoDbParameterGroupApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonDynamoDbParameterGroupApi AmazonDaxv3CreateParameterGroup = new(
        "AmazonDAXV3.CreateParameterGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3CreateParameterGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3CreateParameterGroup => onAmazonDaxv3CreateParameterGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3CreateParameterGroup, Action<string> otherwise)
    {
        if (this == AmazonDaxv3CreateParameterGroup) onAmazonDaxv3CreateParameterGroup();
        else otherwise(Value);
    }
}
