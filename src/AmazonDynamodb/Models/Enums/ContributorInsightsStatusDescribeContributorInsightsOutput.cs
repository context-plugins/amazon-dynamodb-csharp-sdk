using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Current status of contributor insights.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContributorInsightsStatusDescribeContributorInsightsOutput>))]
public sealed class ContributorInsightsStatusDescribeContributorInsightsOutput : OpenStringEnum<ContributorInsightsStatusDescribeContributorInsightsOutput>
{
    private ContributorInsightsStatusDescribeContributorInsightsOutput(string value) : base(value)
    {
    }

    public static readonly ContributorInsightsStatusDescribeContributorInsightsOutput Enabling = new("ENABLING");

    public static readonly ContributorInsightsStatusDescribeContributorInsightsOutput Enabled = new("ENABLED");

    public static readonly ContributorInsightsStatusDescribeContributorInsightsOutput Disabling = new("DISABLING");

    public static readonly ContributorInsightsStatusDescribeContributorInsightsOutput Disabled = new("DISABLED");

    public static readonly ContributorInsightsStatusDescribeContributorInsightsOutput Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onEnabling,
        Func<TResult> onEnabled,
        Func<TResult> onDisabling,
        Func<TResult> onDisabled,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabling => onEnabling(),
            _ when this == Enabled => onEnabled(),
            _ when this == Disabling => onDisabling(),
            _ when this == Disabled => onDisabled(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabling,
        Action onEnabled,
        Action onDisabling,
        Action onDisabled,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Enabling) onEnabling();
        else if (this == Enabled) onEnabled();
        else if (this == Disabling) onDisabling();
        else if (this == Disabled) onDisabled();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
