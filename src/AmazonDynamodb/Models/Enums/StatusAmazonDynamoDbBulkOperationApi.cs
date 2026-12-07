using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The current state of server-side encryption: ENABLING - Server-side encryption is being enabled. ENABLED - Server-side encryption is enabled. DISABLING - Server-side encryption is being disabled. DISABLED - Server-side encryption is disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonDynamoDbBulkOperationApi>))]
public sealed class StatusAmazonDynamoDbBulkOperationApi : OpenStringEnum<StatusAmazonDynamoDbBulkOperationApi>
{
    private StatusAmazonDynamoDbBulkOperationApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonDynamoDbBulkOperationApi Enabling = new("ENABLING");

    public static readonly StatusAmazonDynamoDbBulkOperationApi Enabled = new("ENABLED");

    public static readonly StatusAmazonDynamoDbBulkOperationApi Disabling = new("DISABLING");

    public static readonly StatusAmazonDynamoDbBulkOperationApi Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabling,
        Func<TResult> onEnabled,
        Func<TResult> onDisabling,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabling => onEnabling(),
            _ when this == Enabled => onEnabled(),
            _ when this == Disabling => onDisabling(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabling,
        Action onEnabled,
        Action onDisabling,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Enabling) onEnabling();
        else if (this == Enabled) onEnabled();
        else if (this == Disabling) onDisabling();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
