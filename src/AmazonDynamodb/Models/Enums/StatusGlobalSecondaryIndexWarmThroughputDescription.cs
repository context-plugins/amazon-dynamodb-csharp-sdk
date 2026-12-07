using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Represents the warm throughput status being created or updated on a global secondary index. The status can only be UPDATING or ACTIVE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGlobalSecondaryIndexWarmThroughputDescription>))]
public sealed class StatusGlobalSecondaryIndexWarmThroughputDescription : OpenStringEnum<StatusGlobalSecondaryIndexWarmThroughputDescription>
{
    private StatusGlobalSecondaryIndexWarmThroughputDescription(string value) : base(value)
    {
    }

    public static readonly StatusGlobalSecondaryIndexWarmThroughputDescription Creating = new("CREATING");

    public static readonly StatusGlobalSecondaryIndexWarmThroughputDescription Updating = new("UPDATING");

    public static readonly StatusGlobalSecondaryIndexWarmThroughputDescription Deleting = new("DELETING");

    public static readonly StatusGlobalSecondaryIndexWarmThroughputDescription Active = new("ACTIVE");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onActive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onDeleting,
        Action onActive,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
