using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class ConsumePasswordResetTokenCommandHandler : IRequestHandler<ConsumePasswordResetTokenCommand , RequestResponse<bool>>
    {
        private readonly IGenericRepository<PasswordResetToken, int> _passwordResetTokenRepository;
        public ConsumePasswordResetTokenCommandHandler(IGenericRepository<PasswordResetToken, int> passwordResetTokenRepository)
        {
            _passwordResetTokenRepository = passwordResetTokenRepository;
        }

        public async Task<RequestResponse<bool>> Handle(ConsumePasswordResetTokenCommand request, CancellationToken cancellationToken)
        {
            var resetToken = await _passwordResetTokenRepository.GetByIdAsync(request.TokenId);

            if (resetToken is null || resetToken.IsDeleted || resetToken.IsUsed)
            {
                return RequestResponse<bool>.Fail(
                    400,
                    new Dictionary<string, string[]>
                    {
                        ["Token"] = ["Invalid or already consumed reset token."]
                    }
                );
            }
            resetToken.IsUsed = true;
            resetToken.UpdatedAt = DateTime.UtcNow;

            _passwordResetTokenRepository.Update(resetToken);

            return RequestResponse<bool>.OK(true);
        }
    }
}
