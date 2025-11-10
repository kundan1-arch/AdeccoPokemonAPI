using WebApplication1.Models;
namespace WebApplication1.Services
{
    public interface IPokemonService
    {
        Task<IReadOnlyList<PokemonListItemDto>> GetListAsync(int limit, int offset, CancellationToken ct);
        Task<PokemonSearchResultDto?> SearchAsync(string idOrName, CancellationToken ct);
    }
}
