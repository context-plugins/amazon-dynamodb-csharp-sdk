using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Use ReturnValues if you want to get the item attributes as they appeared before they were deleted. For DeleteItem, the valid values are: NONE - If ReturnValues is not specified, or if its value is NONE, then nothing is returned. (This setting is the default for ReturnValues.) ALL_OLD - The content of the old item is returned. There is no additional cost associated with requesting a return value aside from the small network and processing overhead of receiving a larger response. No read capacity units are consumed. The ReturnValues parameter is used by several DynamoDB operations; however, Dele
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReturnValues>))]
public sealed class ReturnValues : OpenStringEnum<ReturnValues>
{
    private ReturnValues(string value) : base(value)
    {
    }

    public static readonly ReturnValues None = new("NONE");

    public static readonly ReturnValues AllOld = new("ALL_OLD");

    public static readonly ReturnValues UpdatedOld = new("UPDATED_OLD");

    public static readonly ReturnValues AllNew = new("ALL_NEW");

    public static readonly ReturnValues UpdatedNew = new("UPDATED_NEW");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onAllOld,
        Func<TResult> onUpdatedOld,
        Func<TResult> onAllNew,
        Func<TResult> onUpdatedNew,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == AllOld => onAllOld(),
            _ when this == UpdatedOld => onUpdatedOld(),
            _ when this == AllNew => onAllNew(),
            _ when this == UpdatedNew => onUpdatedNew(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onAllOld,
        Action onUpdatedOld,
        Action onAllNew,
        Action onUpdatedNew,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == AllOld) onAllOld();
        else if (this == UpdatedOld) onUpdatedOld();
        else if (this == AllNew) onAllNew();
        else if (this == UpdatedNew) onUpdatedNew();
        else otherwise(Value);
    }
}
