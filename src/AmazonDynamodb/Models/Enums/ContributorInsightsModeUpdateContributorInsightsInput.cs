using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Specifies whether to track all access and throttled events or throttled events only for the DynamoDB table or index.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContributorInsightsModeUpdateContributorInsightsInput>))]
public sealed class ContributorInsightsModeUpdateContributorInsightsInput : OpenStringEnum<ContributorInsightsModeUpdateContributorInsightsInput>
{
    private ContributorInsightsModeUpdateContributorInsightsInput(string value) : base(value)
    {
    }

    public static readonly ContributorInsightsModeUpdateContributorInsightsInput AccessedAndThrottledKeys = new(
        "ACCESSED_AND_THROTTLED_KEYS");

    public static readonly ContributorInsightsModeUpdateContributorInsightsInput ThrottledKeys = new("THROTTLED_KEYS");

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
