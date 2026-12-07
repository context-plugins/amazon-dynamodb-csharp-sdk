using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The updated mode of CloudWatch Contributor Insights that determines whether to monitor all access and throttled events or to track throttled events exclusively.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContributorInsightsModeUpdateContributorInsightsOutput>))]
public sealed class ContributorInsightsModeUpdateContributorInsightsOutput : OpenStringEnum<ContributorInsightsModeUpdateContributorInsightsOutput>
{
    private ContributorInsightsModeUpdateContributorInsightsOutput(string value) : base(value)
    {
    }

    public static readonly ContributorInsightsModeUpdateContributorInsightsOutput AccessedAndThrottledKeys = new(
        "ACCESSED_AND_THROTTLED_KEYS");

    public static readonly ContributorInsightsModeUpdateContributorInsightsOutput ThrottledKeys = new("THROTTLED_KEYS");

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
