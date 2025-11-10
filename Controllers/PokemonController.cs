using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/pokemon")]
        public sealed class PokemonController(IPokemonService service,ILogger<PokemonController> logger) : ControllerBase
        {
        /// GET api/pokemon/list? limit=10&offset=0
        [HttpGet("list")]
        public async Task<ActionResult<IReadOnlyList<PokemonListItemDto>>> GetList( int limit =10, int offset=0, CancellationToken ct = default)
        {
            try
            {
                var data = await service.GetListAsync(limit, offset, ct);
                return Ok(data);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "List failed");
                return StatusCode(500, new { error = "internal error" });
            }

        }
        ///Get api/pokemon/search?idOrName=pikachu
        [HttpGet("search")]
        public async Task<ActionResult<PokemonSearchResultDto>> Search(string idOrName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(idOrName))
                return BadRequest(new { error = "provide idOrName" });
            try
            {
                var result = await service.SearchAsync(idOrName, ct);
                if (result is null)
                    return NotFound(new { error = "Not Found" });
                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Search failed");
                return StatusCode(500, new { error = "Internal error" });
            }
        }
        //Bonus: simple local "story" generator (no external AI Key required).
        // POST api/pokemon/story { "name":"pikachu"}
        [HttpPost("story")]
        public ActionResult<object> Story(StoryRequest req)
        {
            if (string.IsNullOrWhiteSpace(req?.Name))
                return BadRequest(new { error = "Provide name" });
            var name = char.ToUpper(req.Name[0]) + req.Name[1..].ToLower();
            // <=500 chars
            var text = $"{name} darted between tall grass , tail flickering like a tiny comet. " +
                $"it mimicked a roar , then  giggled at the echo . A breeze carried the scent of berries-" +
                $"adventure would wait  until one last bite.";
            return Ok(new { name = name, story = text[..Math.Min(500, text.Length)] });
        }
        public sealed record StoryRequest(string Name);
        
        }
    
}
