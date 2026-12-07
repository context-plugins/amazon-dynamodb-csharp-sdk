using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The data type for the attribute, where: S - the attribute is of type String N - the attribute is of type Number B - the attribute is of type Binary
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeType>))]
public sealed class AttributeType : OpenStringEnum<AttributeType>
{
    private AttributeType(string value) : base(value)
    {
    }

    public static readonly AttributeType S = new("S");

    public static readonly AttributeType N = new("N");

    public static readonly AttributeType B = new("B");

    public TResult Match<TResult>(Func<TResult> onS,
        Func<TResult> onN,
        Func<TResult> onB,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S => onS(),
            _ when this == N => onN(),
            _ when this == B => onB(),
            _ => otherwise(Value)
        };

    public void Match(Action onS, Action onN, Action onB, Action<string> otherwise)
    {
        if (this == S) onS();
        else if (this == N) onN();
        else if (this == B) onB();
        else otherwise(Value);
    }
}
