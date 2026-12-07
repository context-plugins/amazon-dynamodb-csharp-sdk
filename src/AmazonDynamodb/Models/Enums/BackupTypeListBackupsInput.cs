using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The backups from the table specified by BackupType are listed. Where BackupType can be: USER - On-demand backup created by you. (The default setting if no other backup types are specified.) SYSTEM - On-demand backup automatically created by DynamoDB. ALL - All types of on-demand backups (USER and SYSTEM).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BackupTypeListBackupsInput>))]
public sealed class BackupTypeListBackupsInput : OpenStringEnum<BackupTypeListBackupsInput>
{
    private BackupTypeListBackupsInput(string value) : base(value)
    {
    }

    public static readonly BackupTypeListBackupsInput User = new("USER");

    public static readonly BackupTypeListBackupsInput System = new("SYSTEM");

    public static readonly BackupTypeListBackupsInput AwsBackup = new("AWS_BACKUP");

    public static readonly BackupTypeListBackupsInput All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onSystem,
        Func<TResult> onAwsBackup,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == System => onSystem(),
            _ when this == AwsBackup => onAwsBackup(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onSystem, Action onAwsBackup, Action onAll, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == System) onSystem();
        else if (this == AwsBackup) onAwsBackup();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
