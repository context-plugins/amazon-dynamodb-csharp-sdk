using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Replica-specific table class. If not specified, uses the source table's table class.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TableClassOverride>))]
public sealed class TableClassOverride : OpenStringEnum<TableClassOverride>
{
    private TableClassOverride(string value) : base(value)
    {
    }

    public static readonly TableClassOverride Standard = new("STANDARD");

    public static readonly TableClassOverride StandardInfrequentAccess = new("STANDARD_INFREQUENT_ACCESS");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onStandardInfrequentAccess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == StandardInfrequentAccess => onStandardInfrequentAccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onStandardInfrequentAccess, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == StandardInfrequentAccess) onStandardInfrequentAccess();
        else otherwise(Value);
    }
}
