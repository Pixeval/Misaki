using System.Collections.Generic;

namespace Misaki;

/// <summary>
/// The media available for one page, resolved using the current platform session.
/// </summary>
/// <param name="Display">
/// The default source for viewing this page.
/// </param>
/// <param name="Original">
/// The original source when the platform offers it separately from <paramref name="Display" />.
/// </param>
public sealed record ArtworkPage(PageSource Display, PageSource? Original = null)
{
    /// <summary>
    /// Additional previews offered by the platform, excluding <see cref="Display" />.
    /// </summary>
    public IReadOnlyList<PageSource> Previews { get; init; } = [];
}
