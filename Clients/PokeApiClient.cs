using WebApplication1.Models.PokeApiModels;

namespace WebApplication1.Clients
{
    public sealed class PokeApiClient(HttpClient http) : IPokeApiClient
    {
        public async Task<PokemonListResponse> GetPokemonPageAsync(int limit, int offset, CancellationToken ct)
        {
            var url = $"pokemon?limit = {limit} &offset={offset}";
            var res = await http.GetFromJsonAsync<PokemonListResponse>(url, ct);
            return res ?? new PokemonListResponse { Results = [] };

        }
        public async Task<PokemonDetail?>GetPokemonAsync(string idOrName,CancellationToken ct)
        {
            try
            {
                return await http.GetFromJsonAsync<PokemonDetail>($"pokemon/{idOrName}", ct);
            }
            catch(HttpRequestException)
            {
                return null; //404 or network
            }
        }
    }
}
