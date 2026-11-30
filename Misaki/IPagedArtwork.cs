namespace Misaki;

/// <summary>
/// Artwork whose images can be requested by page index. Each page image may contain multiple animation frames.
/// </summary>
public interface IPagedArtwork : IArtworkInfo
{
    int PageCount { get; }
}
