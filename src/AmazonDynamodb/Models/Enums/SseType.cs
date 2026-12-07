using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Server-side encryption type. The only supported value is: KMS - Server-side encryption that uses Key Management Service. The key is stored in your account and is managed by KMS (KMS charges apply).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SseType>))]
public sealed class SseType : OpenStringEnum<SseType>
{
    private SseType(string value) : base(value)
    {
    }

    public static readonly SseType Aes256 = new("AES256");

    public static readonly SseType Kms = new("KMS");

    public TResult Match<TResult>(Func<TResult> onAes256, Func<TResult> onKms, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aes256 => onAes256(),
            _ when this == Kms => onKms(),
            _ => otherwise(Value)
        };

    public void Match(Action onAes256, Action onKms, Action<string> otherwise)
    {
        if (this == Aes256) onAes256();
        else if (this == Kms) onKms();
        else otherwise(Value);
    }
}
