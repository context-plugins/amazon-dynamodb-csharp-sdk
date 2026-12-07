using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The IP address type of the cluster. Values are: ipv4 - IPv4 addresses only ipv6 - IPv6 addresses only dual_stack - Both IPv4 and IPv6 addresses
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkType>))]
public sealed class NetworkType : OpenStringEnum<NetworkType>
{
    private NetworkType(string value) : base(value)
    {
    }

    public static readonly NetworkType Ipv4 = new("ipv4");

    public static readonly NetworkType Ipv6 = new("ipv6");

    public static readonly NetworkType DualStack = new("dual_stack");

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
