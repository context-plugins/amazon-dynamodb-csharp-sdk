using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The mode of CloudWatch Contributor Insights for DynamoDB that determines which events are emitted. Can be set to track all access and throttled events or throttled events only.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContributorInsightsModeDescribeContributorInsightsOutput>))]
public sealed class ContributorInsightsModeDescribeContributorInsightsOutput : OpenStringEnum<ContributorInsightsModeDescribeContributorInsightsOutput>
{
    private ContributorInsightsModeDescribeContributorInsightsOutput(string value) : base(value)
    {
    }

    public static readonly ContributorInsightsModeDescribeContributorInsightsOutput AccessedAndThrottledKeys = new(
        "ACCESSED_AND_THROTTLED_KEYS");

    public static readonly ContributorInsightsModeDescribeContributorInsightsOutput ThrottledKeys = new(
        "THROTTLED_KEYS");

    public TResult Match<TResult>(Func<TResult> onAccessedAndThrottledKeys,
        Func<TResult> onThrottledKeys,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccessedAndThrottledKeys => onAccessedAndThrottledKeys(),
            _ when this == ThrottledKeys => onThrottledKeys(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccessedAndThrottledKeys, Action onThrottledKeys, Action<string> otherwise)
    {
        if (this == AccessedAndThrottledKeys) onAccessedAndThrottledKeys();
        else if (this == ThrottledKeys) onThrottledKeys();
        else otherwise(Value);
    }
}
