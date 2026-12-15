using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class InvalidatePasswordResetCodesCommandHandler : IRequestHandler<InvalidatePasswordResetCodesCommand , RequestResponse<bool>>
    {
        private readonly IGenericRepository<PasswordResetCode, int> _passwordResetCodeRepository;

        public InvalidatePasswordResetCodesCommandHandler
        (
            IGenericRepository<PasswordResetCode, int> passwordResetCodeRepository
        )
        {
            _passwordResetCodeRepository = passwordResetCodeRepository;
        }

        public async Task<RequestResponse<bool>> Handle(InvalidatePasswordResetCodesCommand request, CancellationToken cancellationToken)
        {
            var codes = _passwordResetCodeRepository
                        .GetAll()
                        .Where(x => x.UserId == request.UserId
                               && !x.IsUsed
                               && !x.IsDeleted)
                        .ToList();

            foreach (var code in codes)
            {
                code.IsDeleted = true;
                code.DeletedAt = DateTime.UtcNow;
                code.UpdatedAt = DateTime.UtcNow;

                _passwordResetCodeRepository.Update(code);
            }

            return RequestResponse<bool>.OK(true);
        }
    }
}
