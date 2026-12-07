using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Specifies the consistency mode for a new global table. This parameter is only valid when you create a global table by specifying one or more Create actions in the ReplicaUpdates action list. You can specify one of the following consistency modes: EVENTUAL: Configures a new global table for multi-Region eventual consistency (MREC). This is the default consistency mode for global tables. STRONG: Configures a new global table for multi-Region strong consistency (MRSC). If you don't specify this field, the global table consistency mode defaults to EVENTUAL. For more information about global tables
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MultiRegionConsistencyUpdateTableInput>))]
public sealed class MultiRegionConsistencyUpdateTableInput : OpenStringEnum<MultiRegionConsistencyUpdateTableInput>
{
    private MultiRegionConsistencyUpdateTableInput(string value) : base(value)
    {
    }

    public static readonly MultiRegionConsistencyUpdateTableInput Eventual = new("EVENTUAL");

    public static readonly MultiRegionConsistencyUpdateTableInput Strong = new("STRONG");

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
