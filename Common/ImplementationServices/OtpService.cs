using exam_system.Common.Interfaces.SendOTPInterfaces;
using System.Security.Cryptography;
using System.Text;

namespace exam_system.Common.ImplementationServices
{
    public class OtpService : IOtpService
    {
        private readonly byte[] _key;

        public OtpService(IConfiguration configuration)
        {
            var key = configuration["OtpSettings:HashingKey"];

            if (string.IsNullOrWhiteSpace(key))
                throw new InvalidOperationException(
                    "OTP hashing key is missing.");

            _key = Convert.FromBase64String(key);

            if (_key.Length < 32)
                throw new InvalidOperationException(
                    "OTP hashing key must be at least 32 bytes.");
        }
        public string GenerateOtp()
        {
            return RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        }

        public string HashOtp(string email , string otp)
        {
            var normalizedEmail = email.Trim().ToUpperInvariant();

            var data = Encoding.UTF8.GetBytes(
                $"{normalizedEmail}:{otp}"
            );

            var hash = HMACSHA256.HashData(_key, data);

            return Convert.ToHexString(hash);
        }
    }
}
