using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Indicates the current mode of CloudWatch Contributor Insights, specifying whether it tracks all access and throttled events or throttled events only for the DynamoDB table or index.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContributorInsightsMode>))]
public sealed class ContributorInsightsMode : OpenStringEnum<ContributorInsightsMode>
{
    private ContributorInsightsMode(string value) : base(value)
    {
    }

    public static readonly ContributorInsightsMode AccessedAndThrottledKeys = new("ACCESSED_AND_THROTTLED_KEYS");

    public static readonly ContributorInsightsMode ThrottledKeys = new("THROTTLED_KEYS");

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
