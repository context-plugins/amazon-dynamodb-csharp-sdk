using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The conditions under which changes to this parameter can be applied. For example, requires-reboot indicates that a new value for this parameter will only take effect if a node is rebooted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChangeType>))]
public sealed class ChangeType : OpenStringEnum<ChangeType>
{
    private ChangeType(string value) : base(value)
    {
    }

    public static readonly ChangeType Immediate = new("IMMEDIATE");

    public static readonly ChangeType RequiresReboot = new("REQUIRES_REBOOT");

    public TResult Match<TResult>(Func<TResult> onImmediate,
        Func<TResult> onRequiresReboot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Immediate => onImmediate(),
            _ when this == RequiresReboot => onRequiresReboot(),
            _ => otherwise(Value)
        };

    public void Match(Action onImmediate, Action onRequiresReboot, Action<string> otherwise)
    {
        if (this == Immediate) onImmediate();
        else if (this == RequiresReboot) onRequiresReboot();
        else otherwise(Value);
    }
}
