using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Controls how you are charged for read and write throughput and how you manage capacity. This setting can be changed later. PAY_PER_REQUEST - We recommend using PAY_PER_REQUEST for most DynamoDB workloads. PAY_PER_REQUEST sets the billing mode to On-demand capacity mode. PROVISIONED - We recommend using PROVISIONED for steady workloads with predictable growth where capacity requirements can be reliably forecasted. PROVISIONED sets the billing mode to Provisioned capacity mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BillingModeCreateTableInput>))]
public sealed class BillingModeCreateTableInput : OpenStringEnum<BillingModeCreateTableInput>
{
    private BillingModeCreateTableInput(string value) : base(value)
    {
    }

    public static readonly BillingModeCreateTableInput Provisioned = new("PROVISIONED");

    public static readonly BillingModeCreateTableInput PayPerRequest = new("PAY_PER_REQUEST");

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
