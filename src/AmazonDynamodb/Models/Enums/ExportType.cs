using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The type of export that was performed. Valid values are FULL_EXPORT or INCREMENTAL_EXPORT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExportType>))]
public sealed class ExportType : OpenStringEnum<ExportType>
{
    private ExportType(string value) : base(value)
    {
    }

    public static readonly ExportType FullExport = new("FULL_EXPORT");

    public static readonly ExportType IncrementalExport = new("INCREMENTAL_EXPORT");

    public TResult Match<TResult>(Func<TResult> onFullExport,
        Func<TResult> onIncrementalExport,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FullExport => onFullExport(),
            _ when this == IncrementalExport => onIncrementalExport(),
            _ => otherwise(Value)
        };

    public void Match(Action onFullExport, Action onIncrementalExport, Action<string> otherwise)
    {
        if (this == FullExport) onFullExport();
        else if (this == IncrementalExport) onIncrementalExport();
        else otherwise(Value);
    }
}
