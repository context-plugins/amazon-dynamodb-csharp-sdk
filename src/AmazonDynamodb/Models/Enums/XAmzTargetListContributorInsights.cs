using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListContributorInsights>))]
public sealed class XAmzTargetListContributorInsights : OpenStringEnum<XAmzTargetListContributorInsights>
{
    private XAmzTargetListContributorInsights(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListContributorInsights DynamoDb20120810ListContributorInsights = new(
        "DynamoDB_20120810.ListContributorInsights");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810ListContributorInsights,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810ListContributorInsights => onDynamoDb20120810ListContributorInsights(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810ListContributorInsights, Action<string> otherwise)
    {
        if (this == DynamoDb20120810ListContributorInsights) onDynamoDb20120810ListContributorInsights();
        else otherwise(Value);
    }
}
