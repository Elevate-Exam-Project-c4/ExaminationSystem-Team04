namespace exam_system.Features.Identity.ForgotPassword.ViewModels
{
    public class VerifyPasswordResetOtpViewModel
    {
        public string Email { get; set; } = default!;
        public string Otp { get; set; } = default!;
    }
}
