using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Determines whether item collection metrics are returned. If set to SIZE, the response includes statistics about item collections (if any), that were modified during the operation and are returned in the response. If set to NONE (the default), no statistics are returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReturnItemCollectionMetricsAmazonDynamoDbBulkOperationApi>))]
public sealed class ReturnItemCollectionMetricsAmazonDynamoDbBulkOperationApi : OpenStringEnum<ReturnItemCollectionMetricsAmazonDynamoDbBulkOperationApi>
{
    private ReturnItemCollectionMetricsAmazonDynamoDbBulkOperationApi(string value) : base(value)
    {
    }

    public static readonly ReturnItemCollectionMetricsAmazonDynamoDbBulkOperationApi Size = new("SIZE");

    public static readonly ReturnItemCollectionMetricsAmazonDynamoDbBulkOperationApi None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onSize, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Size => onSize(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onSize, Action onNone, Action<string> otherwise)
    {
        if (this == Size) onSize();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
