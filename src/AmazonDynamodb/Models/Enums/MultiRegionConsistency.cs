using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Indicates one of the following consistency modes for a global table: EVENTUAL: Indicates that the global table is configured for multi-Region eventual consistency (MREC). STRONG: Indicates that the global table is configured for multi-Region strong consistency (MRSC). If you don't specify this field, the global table consistency mode defaults to EVENTUAL. For more information about global tables consistency modes, see Consistency modes in DynamoDB developer guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MultiRegionConsistency>))]
public sealed class MultiRegionConsistency : OpenStringEnum<MultiRegionConsistency>
{
    private MultiRegionConsistency(string value) : base(value)
    {
    }

    public static readonly MultiRegionConsistency Eventual = new("EVENTUAL");

    public static readonly MultiRegionConsistency Strong = new("STRONG");

    public TResult Match<TResult>(Func<TResult> onEventual, Func<TResult> onStrong, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eventual => onEventual(),
            _ when this == Strong => onStrong(),
            _ => otherwise(Value)
        };

    public void Match(Action onEventual, Action onStrong, Action<string> otherwise)
    {
        if (this == Eventual) onEventual();
        else if (this == Strong) onStrong();
        else otherwise(Value);
    }
}
