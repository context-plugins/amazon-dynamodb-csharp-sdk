using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// A value of TOTAL causes consumed capacity information to be returned, and a value of NONE prevents that information from being returned. No other value is valid.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReturnConsumedCapacityTransactGetItemsInput>))]
public sealed class ReturnConsumedCapacityTransactGetItemsInput : OpenStringEnum<ReturnConsumedCapacityTransactGetItemsInput>
{
    private ReturnConsumedCapacityTransactGetItemsInput(string value) : base(value)
    {
    }

    public static readonly ReturnConsumedCapacityTransactGetItemsInput Indexes = new("INDEXES");

    public static readonly ReturnConsumedCapacityTransactGetItemsInput Total = new("TOTAL");

    public static readonly ReturnConsumedCapacityTransactGetItemsInput None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onIndexes,
        Func<TResult> onTotal,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Indexes => onIndexes(),
            _ when this == Total => onTotal(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onIndexes, Action onTotal, Action onNone, Action<string> otherwise)
    {
        if (this == Indexes) onIndexes();
        else if (this == Total) onTotal();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
