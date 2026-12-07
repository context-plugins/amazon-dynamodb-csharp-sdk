using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The current status of replication.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationStatus>))]
public sealed class DestinationStatus : OpenStringEnum<DestinationStatus>
{
    private DestinationStatus(string value) : base(value)
    {
    }

    public static readonly DestinationStatus Enabling = new("ENABLING");

    public static readonly DestinationStatus Active = new("ACTIVE");

    public static readonly DestinationStatus Disabling = new("DISABLING");

    public static readonly DestinationStatus Disabled = new("DISABLED");

    public static readonly DestinationStatus EnableFailed = new("ENABLE_FAILED");

    public static readonly DestinationStatus Updating = new("UPDATING");

    public TResult Match<TResult>(Func<TResult> onEnabling,
        Func<TResult> onActive,
        Func<TResult> onDisabling,
        Func<TResult> onDisabled,
        Func<TResult> onEnableFailed,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabling => onEnabling(),
            _ when this == Active => onActive(),
            _ when this == Disabling => onDisabling(),
            _ when this == Disabled => onDisabled(),
            _ when this == EnableFailed => onEnableFailed(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabling,
        Action onActive,
        Action onDisabling,
        Action onDisabled,
        Action onEnableFailed,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == Enabling) onEnabling();
        else if (this == Active) onActive();
        else if (this == Disabling) onDisabling();
        else if (this == Disabled) onDisabled();
        else if (this == EnableFailed) onEnableFailed();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
