using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Replica-specific table class. If not specified, uses the source table's table class.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReplicaTableClass>))]
public sealed class ReplicaTableClass : OpenStringEnum<ReplicaTableClass>
{
    private ReplicaTableClass(string value) : base(value)
    {
    }

    public static readonly ReplicaTableClass Standard = new("STANDARD");

    public static readonly ReplicaTableClass StandardInfrequentAccess = new("STANDARD_INFREQUENT_ACCESS");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onStandardInfrequentAccess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == StandardInfrequentAccess => onStandardInfrequentAccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onStandardInfrequentAccess, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == StandardInfrequentAccess) onStandardInfrequentAccess();
        else otherwise(Value);
    }
}
