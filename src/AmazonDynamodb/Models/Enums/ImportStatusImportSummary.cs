using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The status of the import operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImportStatusImportSummary>))]
public sealed class ImportStatusImportSummary : OpenStringEnum<ImportStatusImportSummary>
{
    private ImportStatusImportSummary(string value) : base(value)
    {
    }

    public static readonly ImportStatusImportSummary InProgress = new("IN_PROGRESS");

    public static readonly ImportStatusImportSummary Completed = new("COMPLETED");

    public static readonly ImportStatusImportSummary Cancelling = new("CANCELLING");

    public static readonly ImportStatusImportSummary Cancelled = new("CANCELLED");

    public static readonly ImportStatusImportSummary Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onCancelling,
        Func<TResult> onCancelled,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCompleted,
        Action onCancelling,
        Action onCancelled,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Cancelling) onCancelling();
        else if (this == Cancelled) onCancelled();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
