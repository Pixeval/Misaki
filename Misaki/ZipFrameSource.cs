using System;
using System.Collections.Generic;

namespace Misaki;

/// <summary>
/// A ZIP archive containing animation frames in playback order.
/// </summary>
public sealed class ZipFrameSource(
    IImageSize size,
    Uri uri,
    IReadOnlyList<int> delays) : PageSource(size)
{
    /// <summary>
    /// Address of the archive.
    /// </summary>
    public Uri Uri { get; } = uri;

    /// <summary>
    /// Display time in milliseconds for each frame in archive order.
    /// </summary>
    public IReadOnlyList<int> Delays { get; } = delays;
}
