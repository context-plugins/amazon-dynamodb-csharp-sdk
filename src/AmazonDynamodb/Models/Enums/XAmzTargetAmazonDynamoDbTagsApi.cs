using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonDynamoDbTagsApi>))]
public sealed class XAmzTargetAmazonDynamoDbTagsApi : OpenStringEnum<XAmzTargetAmazonDynamoDbTagsApi>
{
    private XAmzTargetAmazonDynamoDbTagsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonDynamoDbTagsApi AmazonDaxv3ListTags = new("AmazonDAXV3.ListTags");

    public TResult Match<TResult>(Func<TResult> onAmazonDaxv3ListTags, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDaxv3ListTags => onAmazonDaxv3ListTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDaxv3ListTags, Action<string> otherwise)
    {
        if (this == AmazonDaxv3ListTags) onAmazonDaxv3ListTags();
        else otherwise(Value);
    }
}
