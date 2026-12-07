using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Determines whether item collection metrics are returned. If set to SIZE, the response includes statistics about item collections, if any, that were modified during the operation are returned in the response. If set to NONE (the default), no statistics are returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReturnItemCollectionMetrics>))]
public sealed class ReturnItemCollectionMetrics : OpenStringEnum<ReturnItemCollectionMetrics>
{
    private ReturnItemCollectionMetrics(string value) : base(value)
    {
    }

    public static readonly ReturnItemCollectionMetrics Size = new("SIZE");

    public static readonly ReturnItemCollectionMetrics None = new("NONE");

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
