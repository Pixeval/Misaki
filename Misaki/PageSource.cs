namespace Misaki;

/// <summary>
/// A representation of one page at a particular resolution.
/// </summary>
public abstract class PageSource : IImageSize
{
    private protected PageSource(IImageSize size)
    {
        Width = size.Width;
        Height = size.Height;
    }

    /// <inheritdoc />
    public int Width { get; }

    /// <inheritdoc />
    public int Height { get; }
}
