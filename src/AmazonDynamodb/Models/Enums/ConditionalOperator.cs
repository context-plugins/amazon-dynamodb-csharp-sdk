using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// This is a legacy parameter. Use FilterExpression instead. For more information, see ConditionalOperator in the Amazon DynamoDB Developer Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConditionalOperator>))]
public sealed class ConditionalOperator : OpenStringEnum<ConditionalOperator>
{
    private ConditionalOperator(string value) : base(value)
    {
    }

    public static readonly ConditionalOperator And = new("AND");

    public static readonly ConditionalOperator Or = new("OR");

    public TResult Match<TResult>(Func<TResult> onAnd, Func<TResult> onOr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == And => onAnd(),
            _ when this == Or => onOr(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnd, Action onOr, Action<string> otherwise)
    {
        if (this == And) onAnd();
        else if (this == Or) onOr();
        else otherwise(Value);
    }
}
