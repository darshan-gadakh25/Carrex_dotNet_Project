using Azure.Core;
using CareerX_dotnet.ApiRequest;
using CareerX_dotnet.Data;
using CareerX_dotnet.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CareerX_dotnet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        public AuthController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthRequest request)
        {
            
            var user = await _context.Users
                .SingleOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
                return Unauthorized("Invalid credentials");

            
            var passwordHasher = new PasswordHasher<Users>();

            var result = passwordHasher.VerifyHashedPassword(
                user,
                user.Password,        
                request.Password     
            );

            if (result != PasswordVerificationResult.Success)
                return Unauthorized("Invalid credentials");

           
            var token = GenerateToken(user.Name, user.Role.ToString());

            return Ok(new
            {
                token,
                user = new
                {
                    userName = user.Name,
                    Emial =user.Email,
                    role = user.Role

                }
            });
        }

        private string GenerateToken(string userName, string role)
        {
            var claims = new[]
            {
        new Claim(ClaimTypes.Name, userName),
        new Claim(ClaimTypes.Role, role)
    };

            var key = new SymmetricSecurityKey(
                  Encoding.UTF8.GetBytes(_configuration["Jwt:Secret"])
            );

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
