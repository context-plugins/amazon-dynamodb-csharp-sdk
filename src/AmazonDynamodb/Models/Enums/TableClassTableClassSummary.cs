using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The table class of the specified table. Valid values are STANDARD and STANDARD_INFREQUENT_ACCESS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TableClassTableClassSummary>))]
public sealed class TableClassTableClassSummary : OpenStringEnum<TableClassTableClassSummary>
{
    private TableClassTableClassSummary(string value) : base(value)
    {
    }

    public static readonly TableClassTableClassSummary Standard = new("STANDARD");

    public static readonly TableClassTableClassSummary StandardInfrequentAccess = new("STANDARD_INFREQUENT_ACCESS");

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
