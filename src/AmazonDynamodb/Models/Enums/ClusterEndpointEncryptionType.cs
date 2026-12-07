using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The type of encryption supported by the cluster's endpoint. Values are: NONE for no encryption TLS for Transport Layer Security
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClusterEndpointEncryptionType>))]
public sealed class ClusterEndpointEncryptionType : OpenStringEnum<ClusterEndpointEncryptionType>
{
    private ClusterEndpointEncryptionType(string value) : base(value)
    {
    }

    public static readonly ClusterEndpointEncryptionType None = new("NONE");

    public static readonly ClusterEndpointEncryptionType Tls = new("TLS");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onTls, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Tls => onTls(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onTls, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Tls) onTls();
        else otherwise(Value);
    }
}
