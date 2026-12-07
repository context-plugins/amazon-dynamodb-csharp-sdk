using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The current state of the replica global secondary index: CREATING - The index is being created. UPDATING - The table/index configuration is being updated. The table/index remains available for data operations when UPDATING DELETING - The index is being deleted. ACTIVE - The index is ready for use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IndexStatusReplicaGlobalSecondaryIndexAutoScalingDescription>))]
public sealed class IndexStatusReplicaGlobalSecondaryIndexAutoScalingDescription : OpenStringEnum<IndexStatusReplicaGlobalSecondaryIndexAutoScalingDescription>
{
    private IndexStatusReplicaGlobalSecondaryIndexAutoScalingDescription(string value) : base(value)
    {
    }

    public static readonly IndexStatusReplicaGlobalSecondaryIndexAutoScalingDescription Creating = new("CREATING");

    public static readonly IndexStatusReplicaGlobalSecondaryIndexAutoScalingDescription Updating = new("UPDATING");

    public static readonly IndexStatusReplicaGlobalSecondaryIndexAutoScalingDescription Deleting = new("DELETING");

    public static readonly IndexStatusReplicaGlobalSecondaryIndexAutoScalingDescription Active = new("ACTIVE");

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
