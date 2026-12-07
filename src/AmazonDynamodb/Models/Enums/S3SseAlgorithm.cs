using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The server-side encryption algorithm for the output objects. Valid values are AES256 and KMS. If you don't specify a value, Amazon S3 applies the destination bucket's default encryption settings.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3SseAlgorithm>))]
public sealed class S3SseAlgorithm : OpenStringEnum<S3SseAlgorithm>
{
    private S3SseAlgorithm(string value) : base(value)
    {
    }

    public static readonly S3SseAlgorithm Aes256 = new("AES256");

    public static readonly S3SseAlgorithm Kms = new("KMS");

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
