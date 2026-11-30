using System;

namespace Misaki;

/// <summary>
/// One media file. Its contents determine the format and whether it has multiple frames.
/// </summary>
public sealed class FileSource(IImageSize size, Uri uri) : PageSource(size)
{
    /// <summary>
    /// Address of the media file.
    /// </summary>
    public Uri Uri { get; } = uri;

    /// <summary>
    /// The provider's suggested file name, when available.
    /// </summary>
    public string? FileName { get; init; }

    /// <summary>
    /// File size in bytes, or zero when the provider does not report it.
    /// </summary>
    public ulong ByteSize { get; init; }
}
