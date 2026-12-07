using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// A comparator for evaluating attributes. For example, equals, greater than, less than, etc. The following comparison operators are available: EQ | NE | LE | LT | GE | GT | NOT_NULL | NULL | CONTAINS | NOT_CONTAINS | BEGINS_WITH | IN | BETWEEN The following are descriptions of each comparison operator. EQ : Equal. EQ is supported for all data types, including lists and maps. AttributeValueList can contain only one AttributeValue element of type String, Number, Binary, String Set, Number Set, or Binary Set. If an item contains an AttributeValue element of a different type than the one provided in
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonOperator>))]
public sealed class ComparisonOperator : OpenStringEnum<ComparisonOperator>
{
    private ComparisonOperator(string value) : base(value)
    {
    }

    public static readonly ComparisonOperator Eq = new("EQ");

    public static readonly ComparisonOperator Ne = new("NE");

    public static readonly ComparisonOperator In = new("IN");

    public static readonly ComparisonOperator Le = new("LE");

    public static readonly ComparisonOperator Lt = new("LT");

    public static readonly ComparisonOperator Ge = new("GE");

    public static readonly ComparisonOperator Gt = new("GT");

    public static readonly ComparisonOperator Between = new("BETWEEN");

    public static readonly ComparisonOperator NotNull = new("NOT_NULL");

    public static readonly ComparisonOperator Null = new("NULL");

    public static readonly ComparisonOperator Contains = new("CONTAINS");

    public static readonly ComparisonOperator NotContains = new("NOT_CONTAINS");

    public static readonly ComparisonOperator BeginsWith = new("BEGINS_WITH");

    public TResult Match<TResult>(Func<TResult> onEq,
        Func<TResult> onNe,
        Func<TResult> onIn,
        Func<TResult> onLe,
        Func<TResult> onLt,
        Func<TResult> onGe,
        Func<TResult> onGt,
        Func<TResult> onBetween,
        Func<TResult> onNotNull,
        Func<TResult> onNull,
        Func<TResult> onContains,
        Func<TResult> onNotContains,
        Func<TResult> onBeginsWith,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eq => onEq(),
            _ when this == Ne => onNe(),
            _ when this == In => onIn(),
            _ when this == Le => onLe(),
            _ when this == Lt => onLt(),
            _ when this == Ge => onGe(),
            _ when this == Gt => onGt(),
            _ when this == Between => onBetween(),
            _ when this == NotNull => onNotNull(),
            _ when this == Null => onNull(),
            _ when this == Contains => onContains(),
            _ when this == NotContains => onNotContains(),
            _ when this == BeginsWith => onBeginsWith(),
            _ => otherwise(Value)
        };

    public void Match(Action onEq,
        Action onNe,
        Action onIn,
        Action onLe,
        Action onLt,
        Action onGe,
        Action onGt,
        Action onBetween,
        Action onNotNull,
        Action onNull,
        Action onContains,
        Action onNotContains,
        Action onBeginsWith,
        Action<string> otherwise)
    {
        if (this == Eq) onEq();
        else if (this == Ne) onNe();
        else if (this == In) onIn();
        else if (this == Le) onLe();
        else if (this == Lt) onLt();
        else if (this == Ge) onGe();
        else if (this == Gt) onGt();
        else if (this == Between) onBetween();
        else if (this == NotNull) onNotNull();
        else if (this == Null) onNull();
        else if (this == Contains) onContains();
        else if (this == NotContains) onNotContains();
        else if (this == BeginsWith) onBeginsWith();
        else otherwise(Value);
    }
}
