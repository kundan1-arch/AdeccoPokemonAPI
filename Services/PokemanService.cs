using Microsoft.Extensions.Caching.Memory;
using WebApplication1.Clients;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public sealed class PokemonService(
        IPokeApiClient client, IMemoryCache cache, ILogger<PokemonService> logger) : IPokemonService
    {
        private static string CacheKey_List(int limit, int offset) => $"list:{limit}:{offset}";
        private static string CacheKey_Detail(string key) => $"detail:{key.ToLowerInvariant()}";
        public async Task<IReadOnlyList<PokemonListItemDto>>GetListAsync(int limit, int offset, CancellationToken ct)
        {
            limit = Math.Clamp(limit,1, 10);
            //cache page of names first
            var page = await client.GetPokemonPageAsync(limit, offset,ct);
            //fetch details in parallel(with per-item cache)
            var tasks = page.Results.Select(async r =>
            {
                var cachekey = CacheKey_Detail(r.Name);
                if (!cache.TryGetValue(cachekey, out WebApplication1.Models.PokeApiModels.PokemonDetail? detail))
                {
                    detail = await client.GetPokemonAsync(r.Name, ct);
                    if (detail is not null)
                        cache.Set(cachekey, detail, TimeSpan.FromMinutes(10));
                }
                return detail;

            }).ToArray();
            var details = await Task.WhenAll(tasks);
            var list = details.Where(d => d is not null)!.Select(d =>
            {
                var abilities = string.Join(",",d!.Abilities.Select(abilities=>abilities.Ability.Name));
                var type = d.Types.FirstOrDefault()?.Type.Name ?? "";
                return new PokemonListItemDto(d.Name, d.Order, abilities, type);

            }).ToList();
            // Page-level cache (optional)
            cache.Set(CacheKey_List(limit,offset), list, TimeSpan.FromMinutes(5));
            return list;
        }
        public async Task<PokemonSearchResultDto?> SearchAsync(string idOrName, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(idOrName))
                return null;
            var key = CacheKey_Detail(idOrName);
            if(!cache.TryGetValue(key, out WebApplication1.Models.PokeApiModels.PokemonDetail? detail))
            {
                detail = await client.GetPokemonAsync(idOrName, ct);
                if(detail is  null) 
                    return null;
                cache.Set(key, detail, TimeSpan.FromMinutes(10));
            }
            var img = detail.Sprites.BackDefault ?? "";
            return new PokemonSearchResultDto(detail.Name, img);
        }
    }
}
