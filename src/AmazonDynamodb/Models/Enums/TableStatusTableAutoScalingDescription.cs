using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The current state of the table: CREATING - The table is being created. UPDATING - The table is being updated. DELETING - The table is being deleted. ACTIVE - The table is ready for use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TableStatusTableAutoScalingDescription>))]
public sealed class TableStatusTableAutoScalingDescription : OpenStringEnum<TableStatusTableAutoScalingDescription>
{
    private TableStatusTableAutoScalingDescription(string value) : base(value)
    {
    }

    public static readonly TableStatusTableAutoScalingDescription Creating = new("CREATING");

    public static readonly TableStatusTableAutoScalingDescription Updating = new("UPDATING");

    public static readonly TableStatusTableAutoScalingDescription Deleting = new("DELETING");

    public static readonly TableStatusTableAutoScalingDescription Active = new("ACTIVE");

    public static readonly TableStatusTableAutoScalingDescription InaccessibleEncryptionCredentials = new(
        "INACCESSIBLE_ENCRYPTION_CREDENTIALS");

    public static readonly TableStatusTableAutoScalingDescription Archiving = new("ARCHIVING");

    public static readonly TableStatusTableAutoScalingDescription Archived = new("ARCHIVED");

    public static readonly TableStatusTableAutoScalingDescription ReplicationNotAuthorized = new(
        "REPLICATION_NOT_AUTHORIZED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onActive,
        Func<TResult> onInaccessibleEncryptionCredentials,
        Func<TResult> onArchiving,
        Func<TResult> onArchived,
        Func<TResult> onReplicationNotAuthorized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Active => onActive(),
            _ when this == InaccessibleEncryptionCredentials => onInaccessibleEncryptionCredentials(),
            _ when this == Archiving => onArchiving(),
            _ when this == Archived => onArchived(),
            _ when this == ReplicationNotAuthorized => onReplicationNotAuthorized(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onDeleting,
        Action onActive,
        Action onInaccessibleEncryptionCredentials,
        Action onArchiving,
        Action onArchived,
        Action onReplicationNotAuthorized,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Active) onActive();
        else if (this == InaccessibleEncryptionCredentials) onInaccessibleEncryptionCredentials();
        else if (this == Archiving) onArchiving();
        else if (this == Archived) onArchived();
        else if (this == ReplicationNotAuthorized) onReplicationNotAuthorized();
        else otherwise(Value);
    }
}
