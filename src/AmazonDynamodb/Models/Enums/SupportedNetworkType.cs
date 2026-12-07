using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SupportedNetworkType>))]
public sealed class SupportedNetworkType : OpenStringEnum<SupportedNetworkType>
{
    private SupportedNetworkType(string value) : base(value)
    {
    }

    public static readonly SupportedNetworkType Ipv4 = new("ipv4");

    public static readonly SupportedNetworkType Ipv6 = new("ipv6");

    public static readonly SupportedNetworkType DualStack = new("dual_stack");

    public TResult Match<TResult>(Func<TResult> onIpv4,
        Func<TResult> onIpv6,
        Func<TResult> onDualStack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Ipv6 => onIpv6(),
            _ when this == DualStack => onDualStack(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onIpv6, Action onDualStack, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Ipv6) onIpv6();
        else if (this == DualStack) onDualStack();
        else otherwise(Value);
    }
}
