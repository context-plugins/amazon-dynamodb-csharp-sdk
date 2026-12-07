using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// An optional parameter that returns the item attributes for a DeleteItem operation that failed a condition check. There is no additional cost associated with requesting a return value aside from the small network and processing overhead of receiving a larger response. No read capacity units are consumed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReturnValuesOnConditionCheckFailureAmazonDynamoDbItemsApi>))]
public sealed class ReturnValuesOnConditionCheckFailureAmazonDynamoDbItemsApi : OpenStringEnum<ReturnValuesOnConditionCheckFailureAmazonDynamoDbItemsApi>
{
    private ReturnValuesOnConditionCheckFailureAmazonDynamoDbItemsApi(string value) : base(value)
    {
    }

    public static readonly ReturnValuesOnConditionCheckFailureAmazonDynamoDbItemsApi AllOld = new("ALL_OLD");

    public static readonly ReturnValuesOnConditionCheckFailureAmazonDynamoDbItemsApi None = new("NONE");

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
