using exam_system.Common.Interfaces.SendOTPInterfaces;
using System.Security.Cryptography;
using System.Text;

namespace exam_system.Common.ImplementationServices
{
    public class OtpService : IOtpService
    {
        public string GenerateOtp()
        {
            return RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        }

        public string HashOtp(string otp)
        {
            var bytes = SHA256.HashData(
                Encoding.UTF8.GetBytes(otp));

            return Convert.ToHexString(bytes);
        }
    }
}
