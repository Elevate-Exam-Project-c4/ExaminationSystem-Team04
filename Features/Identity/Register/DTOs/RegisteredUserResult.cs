namespace exam_system.Features.Identity.Register.DTOs
{
    public record RegisteredUserResult
    (
        Guid UserId,
        string Email,
        bool EmailSent = false
    );
}
