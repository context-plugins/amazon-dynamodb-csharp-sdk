using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonDynamoDbResourcePoliciesApi>))]
public sealed class XAmzTargetAmazonDynamoDbResourcePoliciesApi : OpenStringEnum<XAmzTargetAmazonDynamoDbResourcePoliciesApi>
{
    private XAmzTargetAmazonDynamoDbResourcePoliciesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonDynamoDbResourcePoliciesApi DynamoDb20120810DeleteResourcePolicy = new(
        "DynamoDB_20120810.DeleteResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DeleteResourcePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810DeleteResourcePolicy => onDynamoDb20120810DeleteResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DeleteResourcePolicy, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DeleteResourcePolicy) onDynamoDb20120810DeleteResourcePolicy();
        else otherwise(Value);
    }
}
