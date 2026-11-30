using System;
using System.Collections.Generic;

namespace Misaki;

/// <summary>
/// Individually addressable animation frames in playback order.
/// </summary>
public sealed class FrameSequenceSource(
    IImageSize size,
    IReadOnlyList<(Uri Uri, int MsDelay)> frames) : PageSource(size)
{
    /// <summary>
    /// Address and display time in milliseconds for each frame.
    /// </summary>
    public IReadOnlyList<(Uri Uri, int MsDelay)> Frames { get; } = frames;
}
