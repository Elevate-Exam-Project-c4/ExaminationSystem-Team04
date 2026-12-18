using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class CreatePasswordResetTokenCommandHandler:IRequestHandler<CreatePasswordResetTokenCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<PasswordResetToken, int> _passwordResetTokenRepository;
        public CreatePasswordResetTokenCommandHandler
        (
            IGenericRepository<PasswordResetToken, int> passwordResetTokenRepository
        )
        {
            _passwordResetTokenRepository = passwordResetTokenRepository;
        }

        public async Task<RequestResponse<bool>> Handle(CreatePasswordResetTokenCommand request, CancellationToken cancellationToken)
        {
            var resetToken = new PasswordResetToken
            {
                UserId = request.UserId,
                TokenHash = request.TokenHash,
                ExpiresAt = request.ExpiresAt,
                IsUsed = false,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            await _passwordResetTokenRepository.AddAsync(resetToken, cancellationToken);

            return RequestResponse<bool>.OK(true);
        }
    }
}
