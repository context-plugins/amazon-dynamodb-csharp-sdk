using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Type of encryption used on the bucket where export data is stored. Valid values for S3SseAlgorithm are: AES256 - server-side encryption with Amazon S3 managed keys KMS - server-side encryption with KMS managed keys
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3SseAlgorithmAmazonDynamoDbExportsImportsApi>))]
public sealed class S3SseAlgorithmAmazonDynamoDbExportsImportsApi : OpenStringEnum<S3SseAlgorithmAmazonDynamoDbExportsImportsApi>
{
    private S3SseAlgorithmAmazonDynamoDbExportsImportsApi(string value) : base(value)
    {
    }

    public static readonly S3SseAlgorithmAmazonDynamoDbExportsImportsApi Aes256 = new("AES256");

    public static readonly S3SseAlgorithmAmazonDynamoDbExportsImportsApi Kms = new("KMS");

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
