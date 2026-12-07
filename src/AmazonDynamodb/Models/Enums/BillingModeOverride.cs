using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The billing mode of the restored table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BillingModeOverride>))]
public sealed class BillingModeOverride : OpenStringEnum<BillingModeOverride>
{
    private BillingModeOverride(string value) : base(value)
    {
    }

    public static readonly BillingModeOverride Provisioned = new("PROVISIONED");

    public static readonly BillingModeOverride PayPerRequest = new("PAY_PER_REQUEST");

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
