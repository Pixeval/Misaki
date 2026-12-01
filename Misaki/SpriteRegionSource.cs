using System;
using System.Drawing;

namespace Misaki;

/// <summary>
/// A rectangular region of a sprite sheet, measured in pixels from its top-left corner.
/// </summary>
public sealed class SpriteRegionSource : PageSource
{
    /// <summary>
    /// Creates a source whose dimensions match the region to crop from the sprite sheet.
    /// </summary>
    public SpriteRegionSource(Uri uri, Rectangle region) : base(new ImageSize(region.Width, region.Height))
    {
        ArgumentNullException.ThrowIfNull(uri);
        ArgumentOutOfRangeException.ThrowIfNegative(region.X, nameof(region));
        ArgumentOutOfRangeException.ThrowIfNegative(region.Y, nameof(region));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(region.Width, nameof(region));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(region.Height, nameof(region));
        Uri = uri;
        Region = region;
    }

    /// <summary>
    /// Address of the sprite sheet.
    /// </summary>
    public Uri Uri { get; }

    /// <summary>
    /// The area of the sprite sheet occupied by this image.
    /// </summary>
    public Rectangle Region { get; }
}
