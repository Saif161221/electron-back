using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Poktco.Core.Models.Identity;
using Poktco.Core.Services;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Task<string> CreateTokenAsync(AppUser user)
        {
            var expireDate = DateTime.UtcNow.AddDays(double.Parse(_configuration["JWT:DurationInDays"]!));

            var claims = new List<Claim>
            {
                new Claim("_id", user.Id),
                new Claim("email", user.Email ?? ""),
                new Claim("First_name", user.FirstName ?? ""),
                new Claim("Last_name", user.LastName ?? ""),
                new Claim("role", user.UserRole.ToString()),
                new Claim("isActive", true.ToString().ToLower()),
                new Claim("ss", user.SecurityStamp ?? string.Empty),
                new Claim("expireAt", expireDate.ToString("o")) 
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                claims: claims,
                expires: expireDate,
                signingCredentials: creds
            );

            return Task.FromResult(new JwtSecurityTokenHandler().WriteToken(token));
        }
    }
}

