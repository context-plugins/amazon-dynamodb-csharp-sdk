using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The current state of the global table: CREATING - The global table is being created. UPDATING - The global table is being updated. DELETING - The global table is being deleted. ACTIVE - The global table is ready for use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GlobalTableStatus>))]
public sealed class GlobalTableStatus : OpenStringEnum<GlobalTableStatus>
{
    private GlobalTableStatus(string value) : base(value)
    {
    }

    public static readonly GlobalTableStatus Creating = new("CREATING");

    public static readonly GlobalTableStatus Active = new("ACTIVE");

    public static readonly GlobalTableStatus Deleting = new("DELETING");

    public static readonly GlobalTableStatus Updating = new("UPDATING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onDeleting,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
