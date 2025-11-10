using WebApplication1.Models.PokeApiModels;

namespace WebApplication1.Clients
{
    public interface IPokeApiClient
    {
        Task<PokemonListResponse> GetPokemonPageAsync(int limit, int offset, CancellationToken ct);
        Task<PokemonDetail?> GetPokemonAsync(string idOrName, CancellationToken ct);
    }
}
