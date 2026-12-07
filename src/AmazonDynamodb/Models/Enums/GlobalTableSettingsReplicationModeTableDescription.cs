using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Indicates one of the settings synchronization modes for the global table: ENABLED: Indicates that the settings synchronization mode for the global table is enabled. DISABLED: Indicates that the settings synchronization mode for the global table is disabled. ENABLED_WITH_OVERRIDES: This mode is set by default for a same account global table. Indicates that certain global table settings can be overridden.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GlobalTableSettingsReplicationModeTableDescription>))]
public sealed class GlobalTableSettingsReplicationModeTableDescription : OpenStringEnum<GlobalTableSettingsReplicationModeTableDescription>
{
    private GlobalTableSettingsReplicationModeTableDescription(string value) : base(value)
    {
    }

    public static readonly GlobalTableSettingsReplicationModeTableDescription Enabled = new("ENABLED");

    public static readonly GlobalTableSettingsReplicationModeTableDescription Disabled = new("DISABLED");

    public static readonly GlobalTableSettingsReplicationModeTableDescription EnabledWithOverrides = new(
        "ENABLED_WITH_OVERRIDES");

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
