namespace exam_system.Features.Identity.ForgotPassword.Dtos
{
    public class ValidatedPasswordResetTokenResult
    {
        public Guid UserId { get; set; }
        public int TokenId { get; set; }
    }
}
