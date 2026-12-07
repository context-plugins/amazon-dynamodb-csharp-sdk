using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Specifies the IP protocol(s) the cluster uses for network communications. Values are: ipv4 - The cluster is accessible only through IPv4 addresses ipv6 - The cluster is accessible only through IPv6 addresses dual_stack - The cluster is accessible through both IPv4 and IPv6 addresses. If no explicit NetworkType is provided, the network type is derived based on the subnet group's configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkTypeCreateClusterRequest>))]
public sealed class NetworkTypeCreateClusterRequest : OpenStringEnum<NetworkTypeCreateClusterRequest>
{
    private NetworkTypeCreateClusterRequest(string value) : base(value)
    {
    }

    public static readonly NetworkTypeCreateClusterRequest Ipv4 = new("ipv4");

    public static readonly NetworkTypeCreateClusterRequest Ipv6 = new("ipv6");

    public static readonly NetworkTypeCreateClusterRequest DualStack = new("dual_stack");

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
