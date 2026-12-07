using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The precision of the Kinesis data stream timestamp. The values are either MILLISECOND or MICROSECOND.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApproximateCreationDateTimePrecision>))]
public sealed class ApproximateCreationDateTimePrecision : OpenStringEnum<ApproximateCreationDateTimePrecision>
{
    private ApproximateCreationDateTimePrecision(string value) : base(value)
    {
    }

    public static readonly ApproximateCreationDateTimePrecision Millisecond = new("MILLISECOND");

    public static readonly ApproximateCreationDateTimePrecision Microsecond = new("MICROSECOND");

    public TResult Match<TResult>(Func<TResult> onMillisecond,
        Func<TResult> onMicrosecond,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Millisecond => onMillisecond(),
            _ when this == Microsecond => onMicrosecond(),
            _ => otherwise(Value)
        };

    public void Match(Action onMillisecond, Action onMicrosecond, Action<string> otherwise)
    {
        if (this == Millisecond) onMillisecond();
        else if (this == Microsecond) onMicrosecond();
        else otherwise(Value);
    }
}
