using System.Collections.Generic;

namespace Misaki;

/// <summary>
/// The media available for one page, resolved using the current platform session.
/// </summary>
/// <param name="Display">
/// The default source for viewing this page.
/// </param>
/// <param name="Original">
/// The original source when available. Depending on its configuration, the provider may
/// return <paramref name="Display" /> as a fallback.
/// </param>
public sealed record ArtworkPage(PageSource Display, PageSource? Original = null)
{
    /// <summary>
    /// The previews offered by the platform. This list may include <see cref="Display" />.
    /// </summary>
    public IReadOnlyList<PageSource> Previews { get; init; } = [];
}
