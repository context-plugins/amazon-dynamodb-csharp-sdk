using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Indicates one of the settings synchronization modes for the global table replica: ENABLED: Indicates that the settings synchronization mode for the global table replica is enabled. DISABLED: Indicates that the settings synchronization mode for the global table replica is disabled. ENABLED_WITH_OVERRIDES: This mode is set by default for a same account global table. Indicates that certain global table settings can be overridden.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GlobalTableSettingsReplicationMode>))]
public sealed class GlobalTableSettingsReplicationMode : OpenStringEnum<GlobalTableSettingsReplicationMode>
{
    private GlobalTableSettingsReplicationMode(string value) : base(value)
    {
    }

    public static readonly GlobalTableSettingsReplicationMode Enabled = new("ENABLED");

    public static readonly GlobalTableSettingsReplicationMode Disabled = new("DISABLED");

    public static readonly GlobalTableSettingsReplicationMode EnabledWithOverrides = new("ENABLED_WITH_OVERRIDES");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onEnabledWithOverrides,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == EnabledWithOverrides => onEnabledWithOverrides(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action onEnabledWithOverrides, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == EnabledWithOverrides) onEnabledWithOverrides();
        else otherwise(Value);
    }
}
