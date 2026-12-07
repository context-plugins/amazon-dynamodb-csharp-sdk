using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The current status of the bulk operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BulkOperationStatusBulkOperationSummary>))]
public sealed class BulkOperationStatusBulkOperationSummary : OpenStringEnum<BulkOperationStatusBulkOperationSummary>
{
    private BulkOperationStatusBulkOperationSummary(string value) : base(value)
    {
    }

    public static readonly BulkOperationStatusBulkOperationSummary InProgress = new("IN_PROGRESS");

    public static readonly BulkOperationStatusBulkOperationSummary Completed = new("COMPLETED");

    public static readonly BulkOperationStatusBulkOperationSummary CompletedWithErrors = new("COMPLETED_WITH_ERRORS");

    public static readonly BulkOperationStatusBulkOperationSummary Cancelling = new("CANCELLING");

    public static readonly BulkOperationStatusBulkOperationSummary Cancelled = new("CANCELLED");

    public static readonly BulkOperationStatusBulkOperationSummary Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onCompletedWithErrors,
        Func<TResult> onCancelling,
        Func<TResult> onCancelled,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == CompletedWithErrors => onCompletedWithErrors(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCompleted,
        Action onCompletedWithErrors,
        Action onCancelling,
        Action onCancelled,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == CompletedWithErrors) onCompletedWithErrors();
        else if (this == Cancelling) onCancelling();
        else if (this == Cancelled) onCancelled();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
