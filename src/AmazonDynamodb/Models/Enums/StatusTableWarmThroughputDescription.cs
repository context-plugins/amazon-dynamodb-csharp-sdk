using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Represents warm throughput value of the base table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusTableWarmThroughputDescription>))]
public sealed class StatusTableWarmThroughputDescription : OpenStringEnum<StatusTableWarmThroughputDescription>
{
    private StatusTableWarmThroughputDescription(string value) : base(value)
    {
    }

    public static readonly StatusTableWarmThroughputDescription Creating = new("CREATING");

    public static readonly StatusTableWarmThroughputDescription Updating = new("UPDATING");

    public static readonly StatusTableWarmThroughputDescription Deleting = new("DELETING");

    public static readonly StatusTableWarmThroughputDescription Active = new("ACTIVE");

    public static readonly StatusTableWarmThroughputDescription InaccessibleEncryptionCredentials = new(
        "INACCESSIBLE_ENCRYPTION_CREDENTIALS");

    public static readonly StatusTableWarmThroughputDescription Archiving = new("ARCHIVING");

    public static readonly StatusTableWarmThroughputDescription Archived = new("ARCHIVED");

    public static readonly StatusTableWarmThroughputDescription ReplicationNotAuthorized = new(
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
