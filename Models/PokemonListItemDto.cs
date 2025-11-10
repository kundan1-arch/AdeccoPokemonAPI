namespace WebApplication1.Models
{
    public record PokemonListItemDto(
        string Name,
        int Order,
        string Abilities,
        string Type
        );
    
}
