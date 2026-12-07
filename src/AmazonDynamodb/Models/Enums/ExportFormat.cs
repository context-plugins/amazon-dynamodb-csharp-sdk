using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The format of the exported data. Valid values for ExportFormat are DYNAMODB_JSON or ION.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExportFormat>))]
public sealed class ExportFormat : OpenStringEnum<ExportFormat>
{
    private ExportFormat(string value) : base(value)
    {
    }

    public static readonly ExportFormat DynamodbJson = new("DYNAMODB_JSON");

    public static readonly ExportFormat Ion = new("ION");

    public TResult Match<TResult>(Func<TResult> onDynamodbJson, Func<TResult> onIon, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamodbJson => onDynamodbJson(),
            _ when this == Ion => onIon(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamodbJson, Action onIon, Action<string> otherwise)
    {
        if (this == DynamodbJson) onDynamodbJson();
        else if (this == Ion) onIon();
        else otherwise(Value);
    }
}
