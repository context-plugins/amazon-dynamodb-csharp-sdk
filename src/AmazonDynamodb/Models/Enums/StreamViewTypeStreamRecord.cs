using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The type of data from the modified DynamoDB item that was captured in this stream record: KEYS_ONLY - only the key attributes of the modified item. NEW_IMAGE - the entire item, as it appeared after it was modified. OLD_IMAGE - the entire item, as it appeared before it was modified. NEW_AND_OLD_IMAGES - both the new and the old item images of the item.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StreamViewTypeStreamRecord>))]
public sealed class StreamViewTypeStreamRecord : OpenStringEnum<StreamViewTypeStreamRecord>
{
    private StreamViewTypeStreamRecord(string value) : base(value)
    {
    }

    public static readonly StreamViewTypeStreamRecord NewImage = new("NEW_IMAGE");

    public static readonly StreamViewTypeStreamRecord OldImage = new("OLD_IMAGE");

    public static readonly StreamViewTypeStreamRecord NewAndOldImages = new("NEW_AND_OLD_IMAGES");

    public static readonly StreamViewTypeStreamRecord KeysOnly = new("KEYS_ONLY");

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
