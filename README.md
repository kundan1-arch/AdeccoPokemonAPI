# Adecco Pokemon API

This is a .NET 8 Web API that calls the public PokeAPI and exposes simplified endpoints.

## Endpoints

| Method | URL | Description |
|-------|--------|-----------|
|GET | /api/pokemon/list?limit=10&offset=0
|Get list of Pokemon (max 10)
|GET | /api/pokemon/search?idOrName=pikachu | Search Pokemon by name or ID |
| POST |/api/pokemon/story | Generate a fun 500-char Pokemon story |

## Repository
https://github.com/kundan1-arch/AdeccoPokemonAPI
