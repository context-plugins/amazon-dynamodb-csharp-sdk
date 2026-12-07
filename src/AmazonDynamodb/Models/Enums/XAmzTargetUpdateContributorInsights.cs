using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateContributorInsights>))]
public sealed class XAmzTargetUpdateContributorInsights : OpenStringEnum<XAmzTargetUpdateContributorInsights>
{
    private XAmzTargetUpdateContributorInsights(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateContributorInsights DynamoDb20120810UpdateContributorInsights = new(
        "DynamoDB_20120810.UpdateContributorInsights");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810UpdateContributorInsights,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810UpdateContributorInsights => onDynamoDb20120810UpdateContributorInsights(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810UpdateContributorInsights, Action<string> otherwise)
    {
        if (this == DynamoDb20120810UpdateContributorInsights) onDynamoDb20120810UpdateContributorInsights();
        else otherwise(Value);
    }
}
