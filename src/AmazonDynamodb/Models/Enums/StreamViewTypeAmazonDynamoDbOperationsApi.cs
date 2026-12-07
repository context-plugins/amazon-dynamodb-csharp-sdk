using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Indicates the format of the records within this stream: KEYS_ONLY - only the key attributes of items that were modified in the DynamoDB table. NEW_IMAGE - entire items from the table, as they appeared after they were modified. OLD_IMAGE - entire items from the table, as they appeared before they were modified. NEW_AND_OLD_IMAGES - both the new and the old images of the items from the table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StreamViewTypeAmazonDynamoDbOperationsApi>))]
public sealed class StreamViewTypeAmazonDynamoDbOperationsApi : OpenStringEnum<StreamViewTypeAmazonDynamoDbOperationsApi>
{
    private StreamViewTypeAmazonDynamoDbOperationsApi(string value) : base(value)
    {
    }

    public static readonly StreamViewTypeAmazonDynamoDbOperationsApi NewImage = new("NEW_IMAGE");

    public static readonly StreamViewTypeAmazonDynamoDbOperationsApi OldImage = new("OLD_IMAGE");

    public static readonly StreamViewTypeAmazonDynamoDbOperationsApi NewAndOldImages = new("NEW_AND_OLD_IMAGES");

    public static readonly StreamViewTypeAmazonDynamoDbOperationsApi KeysOnly = new("KEYS_ONLY");

    public TResult Match<TResult>(Func<TResult> onNewImage,
        Func<TResult> onOldImage,
        Func<TResult> onNewAndOldImages,
        Func<TResult> onKeysOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NewImage => onNewImage(),
            _ when this == OldImage => onOldImage(),
            _ when this == NewAndOldImages => onNewAndOldImages(),
            _ when this == KeysOnly => onKeysOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onNewImage,
        Action onOldImage,
        Action onNewAndOldImages,
        Action onKeysOnly,
        Action<string> otherwise)
    {
        if (this == NewImage) onNewImage();
        else if (this == OldImage) onOldImage();
        else if (this == NewAndOldImages) onNewAndOldImages();
        else if (this == KeysOnly) onKeysOnly();
        else otherwise(Value);
    }
}
