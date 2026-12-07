using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Type of compression to be used on the input coming from the imported table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InputCompressionTypeImportTableInput>))]
public sealed class InputCompressionTypeImportTableInput : OpenStringEnum<InputCompressionTypeImportTableInput>
{
    private InputCompressionTypeImportTableInput(string value) : base(value)
    {
    }

    public static readonly InputCompressionTypeImportTableInput Gzip = new("GZIP");

    public static readonly InputCompressionTypeImportTableInput Zstd = new("ZSTD");

    public static readonly InputCompressionTypeImportTableInput None = new("NONE");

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
