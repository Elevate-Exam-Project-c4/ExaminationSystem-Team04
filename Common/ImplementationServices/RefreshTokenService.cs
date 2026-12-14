using exam_system.Common.Interfaces;
using Microsoft.Identity.Client;
using System.Security.Cryptography;

namespace exam_system.Common.ImplementationServices
{
    public class RefreshTokenService : IRefreshTokenService
    {
        public string GenerateToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);

            return Convert.ToBase64String(randomBytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');
        }
        public string HashToken(string token)
        {
            var tokenBytes = System.Text.Encoding.UTF8.GetBytes(token);

            var hashBytes = SHA256.HashData(tokenBytes);

            return Convert.ToHexString(hashBytes);
        }

        public DateTime GetExpirationDate()
        {
            return DateTime.UtcNow.AddDays(7);
        }

    }
}
