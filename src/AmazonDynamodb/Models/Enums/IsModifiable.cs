using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Whether the customer is allowed to modify the parameter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IsModifiable>))]
public sealed class IsModifiable : OpenStringEnum<IsModifiable>
{
    private IsModifiable(string value) : base(value)
    {
    }

    public static readonly IsModifiable True = new("TRUE");

    public static readonly IsModifiable False = new("FALSE");

    public static readonly IsModifiable Conditional = new("CONDITIONAL");

    public TResult Match<TResult>(Func<TResult> onTrue,
        Func<TResult> onFalse,
        Func<TResult> onConditional,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == True => onTrue(),
            _ when this == False => onFalse(),
            _ when this == Conditional => onConditional(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrue, Action onFalse, Action onConditional, Action<string> otherwise)
    {
        if (this == True) onTrue();
        else if (this == False) onFalse();
        else if (this == Conditional) onConditional();
        else otherwise(Value);
    }
}
