using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Represents the current state of server-side encryption. The only supported values are: ENABLED - Server-side encryption is enabled. UPDATING - Server-side encryption is being updated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSseDescription>))]
public sealed class StatusSseDescription : OpenStringEnum<StatusSseDescription>
{
    private StatusSseDescription(string value) : base(value)
    {
    }

    public static readonly StatusSseDescription Enabling = new("ENABLING");

    public static readonly StatusSseDescription Enabled = new("ENABLED");

    public static readonly StatusSseDescription Disabling = new("DISABLING");

    public static readonly StatusSseDescription Disabled = new("DISABLED");

    public static readonly StatusSseDescription Updating = new("UPDATING");

    public TResult Match<TResult>(Func<TResult> onEnabling,
        Func<TResult> onEnabled,
        Func<TResult> onDisabling,
        Func<TResult> onDisabled,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabling => onEnabling(),
            _ when this == Enabled => onEnabled(),
            _ when this == Disabling => onDisabling(),
            _ when this == Disabled => onDisabled(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabling,
        Action onEnabled,
        Action onDisabling,
        Action onDisabled,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == Enabling) onEnabling();
        else if (this == Enabled) onEnabled();
        else if (this == Disabling) onDisabling();
        else if (this == Disabled) onDisabled();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
