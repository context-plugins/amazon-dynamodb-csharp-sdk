using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Indicates the current status of the stream: ENABLING - Streams is currently being enabled on the DynamoDB table. ENABLED - the stream is enabled. DISABLING - Streams is currently being disabled on the DynamoDB table. DISABLED - the stream is disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StreamStatus>))]
public sealed class StreamStatus : OpenStringEnum<StreamStatus>
{
    private StreamStatus(string value) : base(value)
    {
    }

    public static readonly StreamStatus Enabling = new("ENABLING");

    public static readonly StreamStatus Enabled = new("ENABLED");

    public static readonly StreamStatus Disabling = new("DISABLING");

    public static readonly StreamStatus Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabling,
        Func<TResult> onEnabled,
        Func<TResult> onDisabling,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabling => onEnabling(),
            _ when this == Enabled => onEnabled(),
            _ when this == Disabling => onDisabling(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabling,
        Action onEnabled,
        Action onDisabling,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Enabling) onEnabling();
        else if (this == Enabled) onEnabled();
        else if (this == Disabling) onDisabling();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
