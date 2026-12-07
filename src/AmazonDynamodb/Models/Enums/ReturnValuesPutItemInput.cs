using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Use ReturnValues if you want to get the item attributes as they appeared before they were updated with the PutItem request. For PutItem, the valid values are: NONE - If ReturnValues is not specified, or if its value is NONE, then nothing is returned. (This setting is the default for ReturnValues.) ALL_OLD - If PutItem overwrote an attribute name-value pair, then the content of the old item is returned. The values returned are strongly consistent. There is no additional cost associated with requesting a return value aside from the small network and processing overhead of receiving a larger resp
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReturnValuesPutItemInput>))]
public sealed class ReturnValuesPutItemInput : OpenStringEnum<ReturnValuesPutItemInput>
{
    private ReturnValuesPutItemInput(string value) : base(value)
    {
    }

    public static readonly ReturnValuesPutItemInput None = new("NONE");

    public static readonly ReturnValuesPutItemInput AllOld = new("ALL_OLD");

    public static readonly ReturnValuesPutItemInput UpdatedOld = new("UPDATED_OLD");

    public static readonly ReturnValuesPutItemInput AllNew = new("ALL_NEW");

    public static readonly ReturnValuesPutItemInput UpdatedNew = new("UPDATED_NEW");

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
