using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Use ReturnValuesOnConditionCheckFailure to get the item attributes if the Update condition fails. For ReturnValuesOnConditionCheckFailure, the valid values are: NONE and ALL_OLD.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReturnValuesOnConditionCheckFailureUpdate>))]
public sealed class ReturnValuesOnConditionCheckFailureUpdate : OpenStringEnum<ReturnValuesOnConditionCheckFailureUpdate>
{
    private ReturnValuesOnConditionCheckFailureUpdate(string value) : base(value)
    {
    }

    public static readonly ReturnValuesOnConditionCheckFailureUpdate AllOld = new("ALL_OLD");

    public static readonly ReturnValuesOnConditionCheckFailureUpdate None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onAllOld, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AllOld => onAllOld(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllOld, Action onNone, Action<string> otherwise)
    {
        if (this == AllOld) onAllOld();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
