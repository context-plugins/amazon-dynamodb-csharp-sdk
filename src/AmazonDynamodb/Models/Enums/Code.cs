using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The error code associated with the failed PartiQL batch statement.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code ConditionalCheckFailed = new("ConditionalCheckFailed");

    public static readonly Code ItemCollectionSizeLimitExceeded = new("ItemCollectionSizeLimitExceeded");

    public static readonly Code RequestLimitExceeded = new("RequestLimitExceeded");

    public static readonly Code ValidationError = new("ValidationError");

    public static readonly Code ProvisionedThroughputExceeded = new("ProvisionedThroughputExceeded");

    public static readonly Code TransactionConflict = new("TransactionConflict");

    public static readonly Code ThrottlingError = new("ThrottlingError");

    public static readonly Code InternalServerError = new("InternalServerError");

    public static readonly Code ResourceNotFound = new("ResourceNotFound");

    public static readonly Code AccessDenied = new("AccessDenied");

    public static readonly Code DuplicateItem = new("DuplicateItem");

    public TResult Match<TResult>(Func<TResult> onConditionalCheckFailed,
        Func<TResult> onItemCollectionSizeLimitExceeded,
        Func<TResult> onRequestLimitExceeded,
        Func<TResult> onValidationError,
        Func<TResult> onProvisionedThroughputExceeded,
        Func<TResult> onTransactionConflict,
        Func<TResult> onThrottlingError,
        Func<TResult> onInternalServerError,
        Func<TResult> onResourceNotFound,
        Func<TResult> onAccessDenied,
        Func<TResult> onDuplicateItem,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConditionalCheckFailed => onConditionalCheckFailed(),
            _ when this == ItemCollectionSizeLimitExceeded => onItemCollectionSizeLimitExceeded(),
            _ when this == RequestLimitExceeded => onRequestLimitExceeded(),
            _ when this == ValidationError => onValidationError(),
            _ when this == ProvisionedThroughputExceeded => onProvisionedThroughputExceeded(),
            _ when this == TransactionConflict => onTransactionConflict(),
            _ when this == ThrottlingError => onThrottlingError(),
            _ when this == InternalServerError => onInternalServerError(),
            _ when this == ResourceNotFound => onResourceNotFound(),
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == DuplicateItem => onDuplicateItem(),
            _ => otherwise(Value)
        };

    public void Match(Action onConditionalCheckFailed,
        Action onItemCollectionSizeLimitExceeded,
        Action onRequestLimitExceeded,
        Action onValidationError,
        Action onProvisionedThroughputExceeded,
        Action onTransactionConflict,
        Action onThrottlingError,
        Action onInternalServerError,
        Action onResourceNotFound,
        Action onAccessDenied,
        Action onDuplicateItem,
        Action<string> otherwise)
    {
        if (this == ConditionalCheckFailed) onConditionalCheckFailed();
        else if (this == ItemCollectionSizeLimitExceeded) onItemCollectionSizeLimitExceeded();
        else if (this == RequestLimitExceeded) onRequestLimitExceeded();
        else if (this == ValidationError) onValidationError();
        else if (this == ProvisionedThroughputExceeded) onProvisionedThroughputExceeded();
        else if (this == TransactionConflict) onTransactionConflict();
        else if (this == ThrottlingError) onThrottlingError();
        else if (this == InternalServerError) onInternalServerError();
        else if (this == ResourceNotFound) onResourceNotFound();
        else if (this == AccessDenied) onAccessDenied();
        else if (this == DuplicateItem) onDuplicateItem();
        else otherwise(Value);
    }
}
