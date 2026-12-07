using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The current state of the global secondary index: CREATING - The index is being created. UPDATING - The index is being updated. DELETING - The index is being deleted. ACTIVE - The index is ready for use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IndexStatus>))]
public sealed class IndexStatus : OpenStringEnum<IndexStatus>
{
    private IndexStatus(string value) : base(value)
    {
    }

    public static readonly IndexStatus Creating = new("CREATING");

    public static readonly IndexStatus Updating = new("UPDATING");

    public static readonly IndexStatus Deleting = new("DELETING");

    public static readonly IndexStatus Active = new("ACTIVE");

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
