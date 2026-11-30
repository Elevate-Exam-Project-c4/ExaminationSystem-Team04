namespace exam_system.Common.Interfaces.SendOTPInterfaces
{
    public interface IOtpService
    {
        string GenerateOtp();
        string HashOtp(string otp);
    }
}
