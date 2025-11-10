using System.Text.Json.Serialization;

namespace WebApplication1.Models.PokeApiModels
{
    public sealed  class PokemonListResponse
    {
        [JsonPropertyName("results")]
        public List<PokemonRef> Results { get; set; } = new();
    }

    public sealed class PokemonRef
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";
        [JsonPropertyName("Url")]
        public string Url { get; set; } = "";
    }

}
