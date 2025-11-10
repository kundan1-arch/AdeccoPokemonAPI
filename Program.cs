using Microsoft.Extensions.Caching.Memory;
using WebApplication1.Clients;
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);

//Config
builder.Services.Configure<PokeApiOptions>(builder.Configuration.GetSection("PokeApi"));

//HttpClient (typed)
builder.Services.AddHttpClient<IPokeApiClient, PokeApiClient>((sp, http) =>
{
    var opts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<PokeApiOptions>>().Value;
    http.BaseAddress = new Uri(opts.BaseUrl);
});

// caching + DI
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IPokemonService, PokemonService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();

//Options
public sealed class PokeApiOptions
{
    public string BaseUrl { get; set; } = "https://pokeapi.co/api/v2/";
}


