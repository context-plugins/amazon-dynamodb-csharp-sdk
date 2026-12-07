using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The current state of point in time recovery: ENABLED - Point in time recovery is enabled. DISABLED - Point in time recovery is disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PointInTimeRecoveryStatus>))]
public sealed class PointInTimeRecoveryStatus : OpenStringEnum<PointInTimeRecoveryStatus>
{
    private PointInTimeRecoveryStatus(string value) : base(value)
    {
    }

    public static readonly PointInTimeRecoveryStatus Enabled = new("ENABLED");

    public static readonly PointInTimeRecoveryStatus Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
