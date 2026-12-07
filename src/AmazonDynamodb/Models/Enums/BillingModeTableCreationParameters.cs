using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The billing mode for provisioning the table created as part of the import operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BillingModeTableCreationParameters>))]
public sealed class BillingModeTableCreationParameters : OpenStringEnum<BillingModeTableCreationParameters>
{
    private BillingModeTableCreationParameters(string value) : base(value)
    {
    }

    public static readonly BillingModeTableCreationParameters Provisioned = new("PROVISIONED");

    public static readonly BillingModeTableCreationParameters PayPerRequest = new("PAY_PER_REQUEST");

    public TResult Match<TResult>(Func<TResult> onProvisioned,
        Func<TResult> onPayPerRequest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Provisioned => onProvisioned(),
            _ when this == PayPerRequest => onPayPerRequest(),
            _ => otherwise(Value)
        };

    public void Match(Action onProvisioned, Action onPayPerRequest, Action<string> otherwise)
    {
        if (this == Provisioned) onProvisioned();
        else if (this == PayPerRequest) onPayPerRequest();
        else otherwise(Value);
    }
}
