using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The view type that was chosen for the export. Valid values are NEW_AND_OLD_IMAGES and NEW_IMAGES. The default value is NEW_AND_OLD_IMAGES. NEW_AND_OLD_IMAGES exports both the new and old images of each changed item, while NEW_IMAGES exports only the new (latest) image. The view type you choose determines the structure of each item in the output for insert, update, and delete operations. For details and examples of how each view type shapes the export output, see DynamoDB table export output format in the Amazon DynamoDB Developer Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExportViewType>))]
public sealed class ExportViewType : OpenStringEnum<ExportViewType>
{
    private ExportViewType(string value) : base(value)
    {
    }

    public static readonly ExportViewType NewImage = new("NEW_IMAGE");

    public static readonly ExportViewType NewAndOldImages = new("NEW_AND_OLD_IMAGES");

    public TResult Match<TResult>(Func<TResult> onNewImage,
        Func<TResult> onNewAndOldImages,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NewImage => onNewImage(),
            _ when this == NewAndOldImages => onNewAndOldImages(),
            _ => otherwise(Value)
        };

    public void Match(Action onNewImage, Action onNewAndOldImages, Action<string> otherwise)
    {
        if (this == NewImage) onNewImage();
        else if (this == NewAndOldImages) onNewAndOldImages();
        else otherwise(Value);
    }
}
