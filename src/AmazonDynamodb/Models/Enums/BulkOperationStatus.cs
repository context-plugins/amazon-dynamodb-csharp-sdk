using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The current status of the bulk operation can be one of the following values: IN_PROGRESS DynamoDB is processing the input. COMPLETED The bulk operation finished without parsing or validation errors. Condition-check failures do not cause the operation to complete with errors. COMPLETED_WITH_ERRORS The bulk operation finished, but DynamoDB couldn't process at least one input item because of a parsing or validation error. When you enable ERROR output, DynamoDB writes the details to the configured Amazon S3 output location. CANCELLING DynamoDB accepted a cancellation request and is stopping the op
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BulkOperationStatus>))]
public sealed class BulkOperationStatus : OpenStringEnum<BulkOperationStatus>
{
    private BulkOperationStatus(string value) : base(value)
    {
    }

    public static readonly BulkOperationStatus InProgress = new("IN_PROGRESS");

    public static readonly BulkOperationStatus Completed = new("COMPLETED");

    public static readonly BulkOperationStatus CompletedWithErrors = new("COMPLETED_WITH_ERRORS");

    public static readonly BulkOperationStatus Cancelling = new("CANCELLING");

    public static readonly BulkOperationStatus Cancelled = new("CANCELLED");

    public static readonly BulkOperationStatus Failed = new("FAILED");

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
