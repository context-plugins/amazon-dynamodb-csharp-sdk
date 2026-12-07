using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ReturnConsumedCapacity>))]
public sealed class ReturnConsumedCapacity : OpenStringEnum<ReturnConsumedCapacity>
{
    private ReturnConsumedCapacity(string value) : base(value)
    {
    }

    public static readonly ReturnConsumedCapacity Indexes = new("INDEXES");

    public static readonly ReturnConsumedCapacity Total = new("TOTAL");

    public static readonly ReturnConsumedCapacity None = new("NONE");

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
