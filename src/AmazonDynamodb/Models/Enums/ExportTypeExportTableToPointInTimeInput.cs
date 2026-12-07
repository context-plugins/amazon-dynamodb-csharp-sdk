using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Choice of whether to execute as a full export or incremental export. Valid values are FULL_EXPORT or INCREMENTAL_EXPORT. The default value is FULL_EXPORT. If INCREMENTAL_EXPORT is provided, the IncrementalExportSpecification must also be used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExportTypeExportTableToPointInTimeInput>))]
public sealed class ExportTypeExportTableToPointInTimeInput : OpenStringEnum<ExportTypeExportTableToPointInTimeInput>
{
    private ExportTypeExportTableToPointInTimeInput(string value) : base(value)
    {
    }

    public static readonly ExportTypeExportTableToPointInTimeInput FullExport = new("FULL_EXPORT");

    public static readonly ExportTypeExportTableToPointInTimeInput IncrementalExport = new("INCREMENTAL_EXPORT");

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
