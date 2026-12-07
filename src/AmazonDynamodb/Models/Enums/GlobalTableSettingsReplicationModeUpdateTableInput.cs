using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Controls the settings replication mode for a global table replica. This attribute can be defined using UpdateTable operation only on a regional table with values: ENABLED: Defines settings replication on a regional table to be used as a source table for creating Multi-Account Global Table. DISABLED: Remove settings replication on a regional table. Settings replication needs to be defined to ENABLED again in order to create a Multi-Account Global Table using this table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GlobalTableSettingsReplicationModeUpdateTableInput>))]
public sealed class GlobalTableSettingsReplicationModeUpdateTableInput : OpenStringEnum<GlobalTableSettingsReplicationModeUpdateTableInput>
{
    private GlobalTableSettingsReplicationModeUpdateTableInput(string value) : base(value)
    {
    }

    public static readonly GlobalTableSettingsReplicationModeUpdateTableInput Enabled = new("ENABLED");

    public static readonly GlobalTableSettingsReplicationModeUpdateTableInput Disabled = new("DISABLED");

    public static readonly GlobalTableSettingsReplicationModeUpdateTableInput EnabledWithOverrides = new(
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
