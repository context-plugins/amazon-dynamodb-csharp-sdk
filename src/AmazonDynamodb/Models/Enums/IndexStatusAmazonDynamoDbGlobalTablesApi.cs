using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The current status of the global secondary index: CREATING - The global secondary index is being created. UPDATING - The global secondary index is being updated. DELETING - The global secondary index is being deleted. ACTIVE - The global secondary index is ready for use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IndexStatusAmazonDynamoDbGlobalTablesApi>))]
public sealed class IndexStatusAmazonDynamoDbGlobalTablesApi : OpenStringEnum<IndexStatusAmazonDynamoDbGlobalTablesApi>
{
    private IndexStatusAmazonDynamoDbGlobalTablesApi(string value) : base(value)
    {
    }

    public static readonly IndexStatusAmazonDynamoDbGlobalTablesApi Creating = new("CREATING");

    public static readonly IndexStatusAmazonDynamoDbGlobalTablesApi Updating = new("UPDATING");

    public static readonly IndexStatusAmazonDynamoDbGlobalTablesApi Deleting = new("DELETING");

    public static readonly IndexStatusAmazonDynamoDbGlobalTablesApi Active = new("ACTIVE");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onActive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onDeleting,
        Action onActive,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
