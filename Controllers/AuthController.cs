using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FileUploadApi.DTOs;

namespace FileUploadApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;

        public AuthController(IConfiguration config)
        {
            _config = config;
        }

        // Dummy in-memory user store (replace with DB later)
        private static List<(string Id, string Email, string Password)> users = new();

        // ================= REGISTER =================
        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            var userId = Guid.NewGuid().ToString();

            users.Add((userId, dto.Email, dto.Password));

            // Create per-user folder
            var userFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", userId);

            if (!Directory.Exists(userFolder))
                Directory.CreateDirectory(userFolder);

            return Ok(new
            {
                message = "User registered",
                userId = userId
            });
        }

        // ================= LOGIN =================
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = users.FirstOrDefault(u => u.Email == dto.Email && u.Password == dto.Password);

            if (user == default)
                return Unauthorized("Invalid credentials");

            var token = GenerateJwtToken(user.Id, user.Email);

            return Ok(new { token });
        }

        // ================= JWT GENERATION =================
        private string GenerateJwtToken(string userId, string email)
        {
            var claims = new[]
            {
                new Claim("id", userId),                 // used for folder separation
                new Claim(ClaimTypes.Email, email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(
                    Convert.ToDouble(_config["Jwt:DurationInMinutes"])
                ),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

