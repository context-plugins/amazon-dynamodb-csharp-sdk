using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// This is a legacy parameter. Use ConditionExpression instead. For more information, see ConditionalOperator in the Amazon DynamoDB Developer Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConditionalOperatorAmazonDynamoDbItemsApi>))]
public sealed class ConditionalOperatorAmazonDynamoDbItemsApi : OpenStringEnum<ConditionalOperatorAmazonDynamoDbItemsApi>
{
    private ConditionalOperatorAmazonDynamoDbItemsApi(string value) : base(value)
    {
    }

    public static readonly ConditionalOperatorAmazonDynamoDbItemsApi And = new("AND");

    public static readonly ConditionalOperatorAmazonDynamoDbItemsApi Or = new("OR");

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
