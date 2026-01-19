using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PokemonBackend.Models;
using System.IdentityModel.Tokens.Jwt;


namespace PokemonBackend.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class UserPokemonController : ControllerBase
    {
        private readonly ShopContext _ctx;
        public UserPokemonController(ShopContext ctx) => _ctx = ctx;

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)
                                     ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        [HttpGet("mine")]
        public async Task<IActionResult> GetMine()
        {
            var userId = GetUserId();
            if (userId is null) return Unauthorized();

            var mine = await _ctx.UserPokemon
                .Include(up => up.Pokemon)
                .Where(up => up.UserId == userId)
                .ToListAsync();

            return Ok(mine);
        }

        [HttpPost("buy/{pokemonId:int}")]
        public async Task<IActionResult> Buy(int pokemonId)
        {
            var userId = GetUserId();
            if (userId is null) return Unauthorized();

            var p = await _ctx.Pokemon.FindAsync(pokemonId);
            if (p is null) return NotFound("Pokemon not found");

            var up = new UserPokemon
            {
                UserId = userId,
                PokemonId = p.Id,
                Nickname = p.Name
            };

            _ctx.UserPokemon.Add(up);
            await _ctx.SaveChangesAsync();

            // כדי להימנע מהשגיאה של CreatedAtAction – נגדיר Route Name מדויק ל-GetById
            return CreatedAtAction(nameof(GetById), new { id = up.Id }, up);
        }

        [HttpGet("{id:int}", Name = "GetUserPokemonById")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetUserId();
            if (userId is null) return Unauthorized();

            var up = await _ctx.UserPokemon
                .Include(x => x.Pokemon)
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            return up is null ? NotFound() : Ok(up);
        }

        [HttpPost("{id:int}/train")]
        public async Task<IActionResult> Train(int id, [FromQuery] double percent = 5)
        {
            var userId = GetUserId();
            if (userId is null) return Unauthorized();

            var up = await _ctx.UserPokemon.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
            if (up is null) return NotFound();

            if (percent <= 0) percent = 5;
            if (percent > 100) percent = 100;

            up.Strength = Math.Round(up.Strength * (1 + percent / 100.0), 2);
            await _ctx.SaveChangesAsync();

            return Ok(new { up.Id, up.Strength });
        }
    }
}
