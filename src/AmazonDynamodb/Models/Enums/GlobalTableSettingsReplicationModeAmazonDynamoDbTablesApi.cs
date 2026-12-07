using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Controls the settings synchronization mode for the global table. For multi-account global tables, this parameter is required and the only supported value is ENABLED. For same-account global tables, this parameter is set to ENABLED_WITH_OVERRIDES.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GlobalTableSettingsReplicationModeAmazonDynamoDbTablesApi>))]
public sealed class GlobalTableSettingsReplicationModeAmazonDynamoDbTablesApi : OpenStringEnum<GlobalTableSettingsReplicationModeAmazonDynamoDbTablesApi>
{
    private GlobalTableSettingsReplicationModeAmazonDynamoDbTablesApi(string value) : base(value)
    {
    }

    public static readonly GlobalTableSettingsReplicationModeAmazonDynamoDbTablesApi Enabled = new("ENABLED");

    public static readonly GlobalTableSettingsReplicationModeAmazonDynamoDbTablesApi Disabled = new("DISABLED");

    public static readonly GlobalTableSettingsReplicationModeAmazonDynamoDbTablesApi EnabledWithOverrides = new(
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
