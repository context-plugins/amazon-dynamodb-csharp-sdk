using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Export can be in one of the following states: IN_PROGRESS, COMPLETED, or FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExportStatus>))]
public sealed class ExportStatus : OpenStringEnum<ExportStatus>
{
    private ExportStatus(string value) : base(value)
    {
    }

    public static readonly ExportStatus InProgress = new("IN_PROGRESS");

    public static readonly ExportStatus Completed = new("COMPLETED");

    public static readonly ExportStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
