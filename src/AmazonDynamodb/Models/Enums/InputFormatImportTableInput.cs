using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The format of the source data. Valid values for ImportFormat are CSV, DYNAMODB_JSON or ION.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InputFormatImportTableInput>))]
public sealed class InputFormatImportTableInput : OpenStringEnum<InputFormatImportTableInput>
{
    private InputFormatImportTableInput(string value) : base(value)
    {
    }

    public static readonly InputFormatImportTableInput DynamodbJson = new("DYNAMODB_JSON");

    public static readonly InputFormatImportTableInput Ion = new("ION");

    public static readonly InputFormatImportTableInput Csv = new("CSV");

    public TResult Match<TResult>(Func<TResult> onDynamodbJson,
        Func<TResult> onIon,
        Func<TResult> onCsv,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamodbJson => onDynamodbJson(),
            _ when this == Ion => onIon(),
            _ when this == Csv => onCsv(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamodbJson, Action onIon, Action onCsv, Action<string> otherwise)
    {
        if (this == DynamodbJson) onDynamodbJson();
        else if (this == Ion) onIon();
        else if (this == Csv) onCsv();
        else otherwise(Value);
    }
}
