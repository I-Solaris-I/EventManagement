using EventManagement.Application.Abstractions.Services;
using EventManagement.Domain.Entities;
using EventManagement.Infrastructure.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace EventManagement.Infrastructure.Services
{
    /// <summary>
    /// Сервис работы с JWT-токеном
    /// </summary>
    public class JwtTokenService : ITokenService
    {
        private readonly JwtOptions _options;
        public JwtTokenService(IOptions<JwtOptions> options)
        {
            _options = options.Value;
        }
        ///<inheritdoc/>
        public string GenerateToken(Guid userId, UserRole role)
        {
            var key = new SymmetricSecurityKey(Convert.FromBase64String(_options.SecretKey));
            var sc = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var dt = DateTime.UtcNow;

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _options.Issuer,
                Audience = _options.Audience,
                NotBefore = dt,
                IssuedAt = dt,
                Claims = new Dictionary<string, object>
                {
                    [JwtRegisteredClaimNames.Sub] = userId,
                    ["role"] = role.ToString(),
                },
                SigningCredentials = sc,
                Expires = dt.Add(TimeSpan.FromMinutes(_options.ExpiryMinutes))
            };

            return new JsonWebTokenHandler().CreateToken(descriptor);

        }
    }
}
