using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The role that this key attribute will assume: HASH - partition key RANGE - sort key The partition key of an item is also known as its hash attribute. The term "hash attribute" derives from DynamoDB's usage of an internal hash function to evenly distribute data items across partitions, based on their partition key values. The sort key of an item is also known as its range attribute. The term "range attribute" derives from the way DynamoDB stores items with the same partition key physically close together, in sorted order by the sort key value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyType>))]
public sealed class KeyType : OpenStringEnum<KeyType>
{
    private KeyType(string value) : base(value)
    {
    }

    public static readonly KeyType Hash = new("HASH");

    public static readonly KeyType Range = new("RANGE");

    public TResult Match<TResult>(Func<TResult> onHash, Func<TResult> onRange, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hash => onHash(),
            _ when this == Range => onRange(),
            _ => otherwise(Value)
        };

    public void Match(Action onHash, Action onRange, Action<string> otherwise)
    {
        if (this == Hash) onHash();
        else if (this == Range) onRange();
        else otherwise(Value);
    }
}
