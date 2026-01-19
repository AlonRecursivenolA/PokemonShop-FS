using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace PokemonBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PokemonController : ControllerBase
    {
        private readonly ShopContext _ctx;
        public PokemonController(ShopContext ctx) => _ctx = ctx;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _ctx.Pokemon.AsNoTracking().ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOne(int id)
        {
            var p = await _ctx.Pokemon.FindAsync(id);
            return p is null ? NotFound() : Ok(p);
        }
    }
}
