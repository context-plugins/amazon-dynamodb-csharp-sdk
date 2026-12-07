using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The current status of the witness Region in the MRSC global table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WitnessStatus>))]
public sealed class WitnessStatus : OpenStringEnum<WitnessStatus>
{
    private WitnessStatus(string value) : base(value)
    {
    }

    public static readonly WitnessStatus Creating = new("CREATING");

    public static readonly WitnessStatus Deleting = new("DELETING");

    public static readonly WitnessStatus Active = new("ACTIVE");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onDeleting,
        Func<TResult> onActive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating, Action onDeleting, Action onActive, Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Deleting) onDeleting();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
