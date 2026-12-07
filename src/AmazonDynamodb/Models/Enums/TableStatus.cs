using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The current state of the table: CREATING - The table is being created. UPDATING - The table/index configuration is being updated. The table/index remains available for data operations when UPDATING. DELETING - The table is being deleted. ACTIVE - The table is ready for use. INACCESSIBLE_ENCRYPTION_CREDENTIALS - The KMS key used to encrypt the table in inaccessible. Table operations may fail due to failure to use the KMS key. DynamoDB will initiate the table archival process when a table's KMS key remains inaccessible for more than seven days. ARCHIVING - The table is being archived. Operations
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TableStatus>))]
public sealed class TableStatus : OpenStringEnum<TableStatus>
{
    private TableStatus(string value) : base(value)
    {
    }

    public static readonly TableStatus Creating = new("CREATING");

    public static readonly TableStatus Updating = new("UPDATING");

    public static readonly TableStatus Deleting = new("DELETING");

    public static readonly TableStatus Active = new("ACTIVE");

    public static readonly TableStatus InaccessibleEncryptionCredentials = new("INACCESSIBLE_ENCRYPTION_CREDENTIALS");

    public static readonly TableStatus Archiving = new("ARCHIVING");

    public static readonly TableStatus Archived = new("ARCHIVED");

    public static readonly TableStatus ReplicationNotAuthorized = new("REPLICATION_NOT_AUTHORIZED");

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
