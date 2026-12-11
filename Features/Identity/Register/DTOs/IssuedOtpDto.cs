namespace exam_system.Features.Identity.Register.DTOs
{
    public record IssuedOtpDto(
        string Email,
        string FullName,
        string Otp
    );
}
