using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Determines the level of detail about either provisioned or on-demand throughput consumption that is returned in the response. For more information, see TransactGetItems and TransactWriteItems.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReturnConsumedCapacityExecuteTransactionInput>))]
public sealed class ReturnConsumedCapacityExecuteTransactionInput : OpenStringEnum<ReturnConsumedCapacityExecuteTransactionInput>
{
    private ReturnConsumedCapacityExecuteTransactionInput(string value) : base(value)
    {
    }

    public static readonly ReturnConsumedCapacityExecuteTransactionInput Indexes = new("INDEXES");

    public static readonly ReturnConsumedCapacityExecuteTransactionInput Total = new("TOTAL");

    public static readonly ReturnConsumedCapacityExecuteTransactionInput None = new("NONE");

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
