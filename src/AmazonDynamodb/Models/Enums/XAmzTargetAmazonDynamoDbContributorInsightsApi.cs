using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonDynamoDbContributorInsightsApi>))]
public sealed class XAmzTargetAmazonDynamoDbContributorInsightsApi : OpenStringEnum<XAmzTargetAmazonDynamoDbContributorInsightsApi>
{
    private XAmzTargetAmazonDynamoDbContributorInsightsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonDynamoDbContributorInsightsApi DynamoDb20120810DescribeContributorInsights = new(
        "DynamoDB_20120810.DescribeContributorInsights");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DescribeContributorInsights,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DynamoDb20120810DescribeContributorInsights => onDynamoDb20120810DescribeContributorInsights(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DescribeContributorInsights, Action<string> otherwise)
    {
        if (this == DynamoDb20120810DescribeContributorInsights) onDynamoDb20120810DescribeContributorInsights();
        else otherwise(Value);
    }
}
