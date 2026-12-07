using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Controls how you are charged for read and write throughput and how you manage capacity. This setting can be changed later. PROVISIONED - Sets the read/write capacity mode to PROVISIONED. We recommend using PROVISIONED for predictable workloads. PAY_PER_REQUEST - Sets the read/write capacity mode to PAY_PER_REQUEST. We recommend using PAY_PER_REQUEST for unpredictable workloads.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BillingMode>))]
public sealed class BillingMode : OpenStringEnum<BillingMode>
{
    private BillingMode(string value) : base(value)
    {
    }

    public static readonly BillingMode Provisioned = new("PROVISIONED");

    public static readonly BillingMode PayPerRequest = new("PAY_PER_REQUEST");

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
