using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The current state of the replica: CREATING - The replica is being created. UPDATING - The replica is being updated. DELETING - The replica is being deleted. ACTIVE - The replica is ready for use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReplicaStatusReplicaAutoScalingDescription>))]
public sealed class ReplicaStatusReplicaAutoScalingDescription : OpenStringEnum<ReplicaStatusReplicaAutoScalingDescription>
{
    private ReplicaStatusReplicaAutoScalingDescription(string value) : base(value)
    {
    }

    public static readonly ReplicaStatusReplicaAutoScalingDescription Creating = new("CREATING");

    public static readonly ReplicaStatusReplicaAutoScalingDescription CreationFailed = new("CREATION_FAILED");

    public static readonly ReplicaStatusReplicaAutoScalingDescription Updating = new("UPDATING");

    public static readonly ReplicaStatusReplicaAutoScalingDescription Deleting = new("DELETING");

    public static readonly ReplicaStatusReplicaAutoScalingDescription Active = new("ACTIVE");

    public static readonly ReplicaStatusReplicaAutoScalingDescription RegionDisabled = new("REGION_DISABLED");

    public static readonly ReplicaStatusReplicaAutoScalingDescription InaccessibleEncryptionCredentials = new(
        "INACCESSIBLE_ENCRYPTION_CREDENTIALS");

    public static readonly ReplicaStatusReplicaAutoScalingDescription Archiving = new("ARCHIVING");

    public static readonly ReplicaStatusReplicaAutoScalingDescription Archived = new("ARCHIVED");

    public static readonly ReplicaStatusReplicaAutoScalingDescription ReplicationNotAuthorized = new(
        "REPLICATION_NOT_AUTHORIZED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreationFailed,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onActive,
        Func<TResult> onRegionDisabled,
        Func<TResult> onInaccessibleEncryptionCredentials,
        Func<TResult> onArchiving,
        Func<TResult> onArchived,
        Func<TResult> onReplicationNotAuthorized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == CreationFailed => onCreationFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Active => onActive(),
            _ when this == RegionDisabled => onRegionDisabled(),
            _ when this == InaccessibleEncryptionCredentials => onInaccessibleEncryptionCredentials(),
            _ when this == Archiving => onArchiving(),
            _ when this == Archived => onArchived(),
            _ when this == ReplicationNotAuthorized => onReplicationNotAuthorized(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreationFailed,
        Action onUpdating,
        Action onDeleting,
        Action onActive,
        Action onRegionDisabled,
        Action onInaccessibleEncryptionCredentials,
        Action onArchiving,
        Action onArchived,
        Action onReplicationNotAuthorized,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == CreationFailed) onCreationFailed();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Active) onActive();
        else if (this == RegionDisabled) onRegionDisabled();
        else if (this == InaccessibleEncryptionCredentials) onInaccessibleEncryptionCredentials();
        else if (this == Archiving) onArchiving();
        else if (this == Archived) onArchived();
        else if (this == ReplicationNotAuthorized) onReplicationNotAuthorized();
        else otherwise(Value);
    }
}
