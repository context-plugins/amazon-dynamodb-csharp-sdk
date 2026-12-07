using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Enables updating the precision of Kinesis data stream timestamp.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApproximateCreationDateTimePrecisionUpdateKinesisStreamingConfiguration>))]
public sealed class ApproximateCreationDateTimePrecisionUpdateKinesisStreamingConfiguration : OpenStringEnum<ApproximateCreationDateTimePrecisionUpdateKinesisStreamingConfiguration>
{
    private ApproximateCreationDateTimePrecisionUpdateKinesisStreamingConfiguration(string value) : base(value)
    {
    }

    public static readonly ApproximateCreationDateTimePrecisionUpdateKinesisStreamingConfiguration Millisecond = new(
        "MILLISECOND");

    public static readonly ApproximateCreationDateTimePrecisionUpdateKinesisStreamingConfiguration Microsecond = new(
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
