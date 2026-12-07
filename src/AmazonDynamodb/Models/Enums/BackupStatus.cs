using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Backup can be in one of the following states: CREATING, ACTIVE, DELETED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BackupStatus>))]
public sealed class BackupStatus : OpenStringEnum<BackupStatus>
{
    private BackupStatus(string value) : base(value)
    {
    }

    public static readonly BackupStatus Creating = new("CREATING");

    public static readonly BackupStatus Deleted = new("DELETED");

    public static readonly BackupStatus Available = new("AVAILABLE");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onDeleted,
        Func<TResult> onAvailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Deleted => onDeleted(),
            _ when this == Available => onAvailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating, Action onDeleted, Action onAvailable, Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Deleted) onDeleted();
        else if (this == Available) onAvailable();
        else otherwise(Value);
    }
}
