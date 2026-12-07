using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Toggle for the precision of Kinesis data stream timestamp. The values are either MILLISECOND or MICROSECOND.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApproximateCreationDateTimePrecisionEnableKinesisStreamingConfiguration>))]
public sealed class ApproximateCreationDateTimePrecisionEnableKinesisStreamingConfiguration : OpenStringEnum<ApproximateCreationDateTimePrecisionEnableKinesisStreamingConfiguration>
{
    private ApproximateCreationDateTimePrecisionEnableKinesisStreamingConfiguration(string value) : base(value)
    {
    }

    public static readonly ApproximateCreationDateTimePrecisionEnableKinesisStreamingConfiguration Millisecond = new(
        "MILLISECOND");

    public static readonly ApproximateCreationDateTimePrecisionEnableKinesisStreamingConfiguration Microsecond = new(
        "MICROSECOND");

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
