using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The status returned after DynamoDB accepts the cancellation request. This value is CANCELLING. Use DescribeBulkOperation to determine when the operation reaches CANCELLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BulkOperationStatusCancelBulkOperationOutput>))]
public sealed class BulkOperationStatusCancelBulkOperationOutput : OpenStringEnum<BulkOperationStatusCancelBulkOperationOutput>
{
    private BulkOperationStatusCancelBulkOperationOutput(string value) : base(value)
    {
    }

    public static readonly BulkOperationStatusCancelBulkOperationOutput InProgress = new("IN_PROGRESS");

    public static readonly BulkOperationStatusCancelBulkOperationOutput Completed = new("COMPLETED");

    public static readonly BulkOperationStatusCancelBulkOperationOutput CompletedWithErrors = new(
        "COMPLETED_WITH_ERRORS");

    public static readonly BulkOperationStatusCancelBulkOperationOutput Cancelling = new("CANCELLING");

    public static readonly BulkOperationStatusCancelBulkOperationOutput Cancelled = new("CANCELLED");

    public static readonly BulkOperationStatusCancelBulkOperationOutput Failed = new("FAILED");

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
