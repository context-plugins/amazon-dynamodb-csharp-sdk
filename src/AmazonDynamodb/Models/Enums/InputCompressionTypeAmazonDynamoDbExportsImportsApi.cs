using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The compression options for the data that has been imported into the target table. The values are NONE, GZIP, or ZSTD.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InputCompressionTypeAmazonDynamoDbExportsImportsApi>))]
public sealed class InputCompressionTypeAmazonDynamoDbExportsImportsApi : OpenStringEnum<InputCompressionTypeAmazonDynamoDbExportsImportsApi>
{
    private InputCompressionTypeAmazonDynamoDbExportsImportsApi(string value) : base(value)
    {
    }

    public static readonly InputCompressionTypeAmazonDynamoDbExportsImportsApi Gzip = new("GZIP");

    public static readonly InputCompressionTypeAmazonDynamoDbExportsImportsApi Zstd = new("ZSTD");

    public static readonly InputCompressionTypeAmazonDynamoDbExportsImportsApi None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onGzip,
        Func<TResult> onZstd,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gzip => onGzip(),
            _ when this == Zstd => onZstd(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onGzip, Action onZstd, Action onNone, Action<string> otherwise)
    {
        if (this == Gzip) onGzip();
        else if (this == Zstd) onZstd();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
