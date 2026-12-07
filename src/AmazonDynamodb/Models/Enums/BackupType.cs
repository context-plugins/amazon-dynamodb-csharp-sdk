using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// BackupType: USER - You create and manage these using the on-demand backup feature. SYSTEM - If you delete a table with point-in-time recovery enabled, a SYSTEM backup is automatically created and is retained for 35 days (at no additional cost). System backups allow you to restore the deleted table to the state it was in just before the point of deletion. AWS_BACKUP - On-demand backup created by you from Backup service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BackupType>))]
public sealed class BackupType : OpenStringEnum<BackupType>
{
    private BackupType(string value) : base(value)
    {
    }

    public static readonly BackupType User = new("USER");

    public static readonly BackupType System = new("SYSTEM");

    public static readonly BackupType AwsBackup = new("AWS_BACKUP");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onSystem,
        Func<TResult> onAwsBackup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == System => onSystem(),
            _ when this == AwsBackup => onAwsBackup(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onSystem, Action onAwsBackup, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == System) onSystem();
        else if (this == AwsBackup) onAwsBackup();
        else otherwise(Value);
    }
}
