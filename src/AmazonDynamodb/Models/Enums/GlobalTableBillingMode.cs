using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The billing mode of the global table. If GlobalTableBillingMode is not specified, the global table defaults to PROVISIONED capacity billing mode. PROVISIONED - We recommend using PROVISIONED for predictable workloads. PROVISIONED sets the billing mode to Provisioned capacity mode. PAY_PER_REQUEST - We recommend using PAY_PER_REQUEST for unpredictable workloads. PAY_PER_REQUEST sets the billing mode to On-demand capacity mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GlobalTableBillingMode>))]
public sealed class GlobalTableBillingMode : OpenStringEnum<GlobalTableBillingMode>
{
    private GlobalTableBillingMode(string value) : base(value)
    {
    }

    public static readonly GlobalTableBillingMode Provisioned = new("PROVISIONED");

    public static readonly GlobalTableBillingMode PayPerRequest = new("PAY_PER_REQUEST");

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
