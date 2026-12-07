using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ReturnConsumedCapacityTransactWriteItemsInput>))]
public sealed class ReturnConsumedCapacityTransactWriteItemsInput : OpenStringEnum<ReturnConsumedCapacityTransactWriteItemsInput>
{
    private ReturnConsumedCapacityTransactWriteItemsInput(string value) : base(value)
    {
    }

    public static readonly ReturnConsumedCapacityTransactWriteItemsInput Indexes = new("INDEXES");

    public static readonly ReturnConsumedCapacityTransactWriteItemsInput Total = new("TOTAL");

    public static readonly ReturnConsumedCapacityTransactWriteItemsInput None = new("NONE");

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
