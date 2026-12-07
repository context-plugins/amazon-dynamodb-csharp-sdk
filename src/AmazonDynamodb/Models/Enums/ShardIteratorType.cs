using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Determines how the shard iterator is used to start reading stream records from the shard: AT_SEQUENCE_NUMBER - Start reading exactly from the position denoted by a specific sequence number. AFTER_SEQUENCE_NUMBER - Start reading right after the position denoted by a specific sequence number. TRIM_HORIZON - Start reading at the last (untrimmed) stream record, which is the oldest record in the shard. In DynamoDB Streams, there is a 24 hour limit on data retention. Stream records whose age exceeds this limit are subject to removal (trimming) from the stream. LATEST - Start reading just after the m
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ShardIteratorType>))]
public sealed class ShardIteratorType : OpenStringEnum<ShardIteratorType>
{
    private ShardIteratorType(string value) : base(value)
    {
    }

    public static readonly ShardIteratorType TrimHorizon = new("TRIM_HORIZON");

    public static readonly ShardIteratorType Latest = new("LATEST");

    public static readonly ShardIteratorType AtSequenceNumber = new("AT_SEQUENCE_NUMBER");

    public static readonly ShardIteratorType AfterSequenceNumber = new("AFTER_SEQUENCE_NUMBER");

    public static readonly ShardIteratorType AtTimestamp = new("AT_TIMESTAMP");

    public TResult Match<TResult>(Func<TResult> onTrimHorizon,
        Func<TResult> onLatest,
        Func<TResult> onAtSequenceNumber,
        Func<TResult> onAfterSequenceNumber,
        Func<TResult> onAtTimestamp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TrimHorizon => onTrimHorizon(),
            _ when this == Latest => onLatest(),
            _ when this == AtSequenceNumber => onAtSequenceNumber(),
            _ when this == AfterSequenceNumber => onAfterSequenceNumber(),
            _ when this == AtTimestamp => onAtTimestamp(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrimHorizon,
        Action onLatest,
        Action onAtSequenceNumber,
        Action onAfterSequenceNumber,
        Action onAtTimestamp,
        Action<string> otherwise)
    {
        if (this == TrimHorizon) onTrimHorizon();
        else if (this == Latest) onLatest();
        else if (this == AtSequenceNumber) onAtSequenceNumber();
        else if (this == AfterSequenceNumber) onAfterSequenceNumber();
        else if (this == AtTimestamp) onAtTimestamp();
        else otherwise(Value);
    }
}
