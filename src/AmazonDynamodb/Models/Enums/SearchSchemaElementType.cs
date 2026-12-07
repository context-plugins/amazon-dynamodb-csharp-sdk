using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The role of the attribute in the search schema. Valid values: HASH - A partition key that partitions the vector index for independent scaling. When specified, you must provide this attribute's value in the SearchConditionExpression. INLINE_FILTER - An attribute projected into the vector index for filtering at the storage layer during search. Inline filters are optional in the SearchConditionExpression.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SearchSchemaElementType>))]
public sealed class SearchSchemaElementType : OpenStringEnum<SearchSchemaElementType>
{
    private SearchSchemaElementType(string value) : base(value)
    {
    }

    public static readonly SearchSchemaElementType Hash = new("HASH");

    public static readonly SearchSchemaElementType InlineFilter = new("INLINE_FILTER");

    public TResult Match<TResult>(Func<TResult> onHash,
        Func<TResult> onInlineFilter,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hash => onHash(),
            _ when this == InlineFilter => onInlineFilter(),
            _ => otherwise(Value)
        };

    public void Match(Action onHash, Action onInlineFilter, Action<string> otherwise)
    {
        if (this == Hash) onHash();
        else if (this == InlineFilter) onInlineFilter();
        else otherwise(Value);
    }
}
