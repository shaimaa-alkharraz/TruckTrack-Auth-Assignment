using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Security;

namespace TruckTrack.Infra.Security
{
    public class JwtTokenService(IOptions<JwtSettings> options) : ITokenService
    {
        public (string Token, DateTime ExpiresAt) CreateToken(User user)
        {
            var jwt = options.Value;
            var expiresAt = DateTime.UtcNow.AddHours(jwt.ExpiresInHours);
            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = jwt.Issuer,
                Audience = jwt.Audience,
                Expires = expiresAt,
                Subject = new ClaimsIdentity(
[
    new Claim("sub", user.Id.ToString()),
    new Claim(ClaimTypes.Email, user.Email),
    new Claim("role", user.Role?.Name ?? string.Empty ),
    new Claim("jti", Guid.NewGuid().ToString())
]),
                SigningCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            SecurityAlgorithms.HmacSha256)
            };
            return (new JsonWebTokenHandler().CreateToken(descriptor), expiresAt);
        }
    }
}
