using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The format of the input objects. DYNAMODB_JSON uses JSON Lines, with one JSON record per line. ION uses a sequence of Ion structs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InputFormat>))]
public sealed class InputFormat : OpenStringEnum<InputFormat>
{
    private InputFormat(string value) : base(value)
    {
    }

    public static readonly InputFormat DynamodbJson = new("DYNAMODB_JSON");

    public static readonly InputFormat Ion = new("ION");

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
