using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The compression type of the input objects. Valid values are GZIP, ZSTD, and NONE. If you don't specify a value, DynamoDB uses NONE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InputCompressionType>))]
public sealed class InputCompressionType : OpenStringEnum<InputCompressionType>
{
    private InputCompressionType(string value) : base(value)
    {
    }

    public static readonly InputCompressionType Gzip = new("GZIP");

    public static readonly InputCompressionType Zstd = new("ZSTD");

    public static readonly InputCompressionType None = new("NONE");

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
