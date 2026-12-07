using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The TTL status for the table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimeToLiveStatus>))]
public sealed class TimeToLiveStatus : OpenStringEnum<TimeToLiveStatus>
{
    private TimeToLiveStatus(string value) : base(value)
    {
    }

    public static readonly TimeToLiveStatus Enabling = new("ENABLING");

    public static readonly TimeToLiveStatus Disabling = new("DISABLING");

    public static readonly TimeToLiveStatus Enabled = new("ENABLED");

    public static readonly TimeToLiveStatus Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabling,
        Func<TResult> onDisabling,
        Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabling => onEnabling(),
            _ when this == Disabling => onDisabling(),
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabling,
        Action onDisabling,
        Action onEnabled,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Enabling) onEnabling();
        else if (this == Disabling) onDisabling();
        else if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
