using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// When an item in the table is modified, StreamViewType determines what information is written to the stream for this table. Valid values for StreamViewType are: KEYS_ONLY - Only the key attributes of the modified item are written to the stream. NEW_IMAGE - The entire item, as it appears after it was modified, is written to the stream. OLD_IMAGE - The entire item, as it appeared before it was modified, is written to the stream. NEW_AND_OLD_IMAGES - Both the new and the old item images of the item are written to the stream.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StreamViewType>))]
public sealed class StreamViewType : OpenStringEnum<StreamViewType>
{
    private StreamViewType(string value) : base(value)
    {
    }

    public static readonly StreamViewType NewImage = new("NEW_IMAGE");

    public static readonly StreamViewType OldImage = new("OLD_IMAGE");

    public static readonly StreamViewType NewAndOldImages = new("NEW_AND_OLD_IMAGES");

    public static readonly StreamViewType KeysOnly = new("KEYS_ONLY");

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
