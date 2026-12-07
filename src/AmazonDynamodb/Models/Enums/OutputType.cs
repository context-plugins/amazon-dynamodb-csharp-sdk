using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OutputType>))]
public sealed class OutputType : OpenStringEnum<OutputType>
{
    private OutputType(string value) : base(value)
    {
    }

    public static readonly OutputType Error = new("ERROR");

    public static readonly OutputType ConditionCheckFailure = new("CONDITION_CHECK_FAILURE");

    public TResult Match<TResult>(Func<TResult> onError,
        Func<TResult> onConditionCheckFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Error => onError(),
            _ when this == ConditionCheckFailure => onConditionCheckFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onError, Action onConditionCheckFailure, Action<string> otherwise)
    {
        if (this == Error) onError();
        else if (this == ConditionCheckFailure) onConditionCheckFailure();
        else otherwise(Value);
    }
}
