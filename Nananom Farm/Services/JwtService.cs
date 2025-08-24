using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Nananom_Farm.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Nananom_Farm.Services
{
    public class JwtService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public JwtService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        /// <summary>
        /// Generate a JWT token for the given user
        /// </summary>
        public string GenerateToken(Users user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtConfig:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // 🔑 claims stored inside the token
            var claims = new[]
            {
                // "sub" = subject (standard claim for unique identifier)
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),

                // custom "id" claim so you can fetch it directly
                new Claim("id", user.Id.ToString()),

                // email & full name
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim("fullName", user.FullName ?? ""),

                // role (used with [Authorize(Roles = "...")])
                new Claim(ClaimTypes.Role, user.Role?.Name ?? ""),

                // unique token id
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // create the token
            var token = new JwtSecurityToken(
                issuer: _configuration["JwtConfig:Issuer"],
                audience: _configuration["JwtConfig:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials
            );

            // return string version of token
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>
        /// Authenticate user from email + password
        /// </summary>
        public async Task<Users?> Authenticate(string email, string password)
        {
            // include role since we need it for claims
            var user = await _context.Users
                                     .Include(u => u.Role)
                                     .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || !Users.VerifyPassword(password, user.Password ?? ""))
            {
                return null;
            }

            return user;
        }
    }
}
