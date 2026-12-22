using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class InvalidatePasswordResetTokensCommandHandler : IRequestHandler<InvalidatePasswordResetTokensCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<PasswordResetToken, int> _passwordResetTokenRepository;

        public InvalidatePasswordResetTokensCommandHandler
        (
            IGenericRepository<PasswordResetToken , int> passwordResetTokenRepository
        )
        {
            _passwordResetTokenRepository = passwordResetTokenRepository;
        }
        public async Task<RequestResponse<bool>> Handle(InvalidatePasswordResetTokensCommand request, CancellationToken cancellationToken)
        {
            var tokens = _passwordResetTokenRepository
                        .GetAll()
                        .Where(x => x.UserId == request.UserId
                               && !x.IsUsed
                               && !x.IsDeleted)
                        .ToList();

            foreach (var token in tokens)
            {
                token.IsDeleted = true;
                token.DeletedAt = DateTime.UtcNow;
                token.UpdatedAt = DateTime.UtcNow;

                _passwordResetTokenRepository.Update(token);
            }

            return RequestResponse<bool>.OK(true);
        }
    }
}
