using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PokemonBackend.DTOs;
using PokemonBackend.Models;

namespace PokemonBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {


            private readonly UserManager<AppUser> _userManager;
            private readonly IConfiguration _config;

            public AuthController(UserManager<AppUser> userManager, IConfiguration config)
            {
                _userManager = userManager;
                _config = config;
            }

            [HttpPost("register")]
            public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
            {
                var user = new AppUser { UserName = dto.UserName, Email = dto.Email };
                var result = await _userManager.CreateAsync(user, dto.Password);
                if (!result.Succeeded)
                    return BadRequest(result.Errors);

                return await CreateToken(user);
            }

            [HttpPost("login")]
            public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
            {
                var user = await _userManager.FindByEmailAsync(dto.Email);
                if (user == null) return Unauthorized();

                var passwordOk = await _userManager.CheckPasswordAsync(user, dto.Password);
                if (!passwordOk) return Unauthorized();

                return await CreateToken(user);
            }

            private async Task<AuthResponseDto> CreateToken(AppUser user)
            {
                var jwt = _config.GetSection("Jwt");
                var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim("username", user.UserName ?? "")
            };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                var token = new JwtSecurityToken(
                    issuer: jwt["Issuer"],
                    audience: jwt["Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddDays(7),
                    signingCredentials: creds);

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                return new AuthResponseDto
                {
                    Token = tokenString,
                    UserName = user.UserName ?? "",
                    Email = user.Email ?? ""
                };
            }
        }
    
}
