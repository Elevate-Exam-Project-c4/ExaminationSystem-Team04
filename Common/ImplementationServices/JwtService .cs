using exam_system.Common.Interfaces.JWTService;
using exam_system.Common.Settings;
using exam_system.Domain.Entities.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace exam_system.Common.ImplementationServices
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _jwtSettings;

        public JwtService(IOptions<JwtSettings> jwtOptions)
        {
            _jwtSettings = jwtOptions.Value;
        }
        public string GenerateAccessToken(ApplicationUser user)
        {
            // 1. Read the secret key and create signing credentials.
            var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_jwtSettings.SecretKey)
                );

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 2. Add the user's information as claims.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            // 3. Create the JWT.
            var token = new JwtSecurityToken
                        (
                            issuer: _jwtSettings.Issuer,
                            audience: _jwtSettings.Audience,
                            claims: claims,
                            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                            signingCredentials: credentials
                        );
            // 4. Serialize the JWT into a string.
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
