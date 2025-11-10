using System.Text.Json.Serialization;

namespace WebApplication1.Models.PokeApiModels
{
    public sealed class PokemonDetail
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("order")]
        public int Order { get; set; }
        [JsonPropertyName("abilities")]
        public List<PokemonAbility> Abilities { get; set; } = new();
        [JsonPropertyName("types")]
        public List<PokemonTypeSlot> Types { get; set; } = new();
        [JsonPropertyName("sprites")]
        public Sprites Sprites { get; set; } = new();
    }

    public sealed class PokemonAbility
    {
        [JsonPropertyName("ability")]
        public NamedApiResource Ability { get; set; } = new();
    }
    public sealed class PokemonTypeSlot
    {
        [JsonPropertyName("type")]
        public NamedApiResource Type { get; set; } = new();
    }
    public sealed class NamedApiResource
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
    public sealed class Sprites
    {
        [JsonPropertyName("back_default")]
        public string? BackDefault { get; set; }
    }

}
