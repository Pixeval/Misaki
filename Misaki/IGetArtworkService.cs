using System.Threading;
using System.Threading.Tasks;

namespace Misaki;

public interface IGetArtworkService : IMisakiService
{
    Task<IArtworkInfo> GetArtworkAsync(string id, CancellationToken token = default);

    /// <summary>
    /// Resolves the media sources for one zero-based page using this session.
    /// </summary>
    ValueTask<ArtworkPage> GetPageAsync(
        IPagedArtwork artwork,
        int pageIndex,
        CancellationToken token = default);
}
