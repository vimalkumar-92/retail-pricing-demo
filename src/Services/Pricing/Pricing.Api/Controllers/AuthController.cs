using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Pricing.Application.DTOs;
using Pricing.Domain;
using Pricing.Infrastructure;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Pricing.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _repository;
        private readonly IConfiguration _config;

        public AuthController(IUserRepository repository, IConfiguration config)
        {
            _repository = repository;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _repository.GetByEmailAsync(request.Email);
            
            // SECURITY WARNING: Storing and comparing passwords in plaintext is NOT recommended for production.
            if (user == null || request.Password != user.PasswordHash)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            var token = GenerateJwtToken(user);
            return Ok(new { 
                token, 
                user = new { user.FullName, user.Email, user.Role } 
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (await _repository.EmailExistsAsync(request.Email))
            {
                return BadRequest(new { message = "User already exists" });
            }

            var user = new User
            {
                Email = request.Email,
                FullName = request.FullName,
                PasswordHash = request.Password, // Store raw password
                Role = "Admin",
                Region = "Global"
            };

            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();

            return Ok(new { message = "User registered successfully" });
        }

        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "a_very_long_secret_key_for_retail_pricing_development"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"] ?? "RetailPricing",
                audience: _config["Jwt:Audience"] ?? "RetailPricingWeb",
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
