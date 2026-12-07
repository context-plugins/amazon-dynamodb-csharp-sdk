using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// ContinuousBackupsStatus can be one of the following states: ENABLED, DISABLED
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContinuousBackupsStatus>))]
public sealed class ContinuousBackupsStatus : OpenStringEnum<ContinuousBackupsStatus>
{
    private ContinuousBackupsStatus(string value) : base(value)
    {
    }

    public static readonly ContinuousBackupsStatus Enabled = new("ENABLED");

    public static readonly ContinuousBackupsStatus Disabled = new("DISABLED");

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
