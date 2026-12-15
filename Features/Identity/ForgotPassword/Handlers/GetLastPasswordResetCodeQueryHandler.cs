using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class GetLastPasswordResetCodeQueryHandler : IRequestHandler<GetLastPasswordResetCodeQuery , RequestResponse<DateTime?>>
    {
        private readonly IGenericRepository<PasswordResetCode, int> _passwordResetCodeRepository;

        public GetLastPasswordResetCodeQueryHandler
        (
            IGenericRepository<PasswordResetCode, int> passwordResetCodeRepository
        )
        {
            _passwordResetCodeRepository = passwordResetCodeRepository;
        }

        public async Task<RequestResponse<DateTime?>> Handle(GetLastPasswordResetCodeQuery request, CancellationToken cancellationToken)
        {
            var lastCreatedAt = await _passwordResetCodeRepository
                                .GetAllIgnoringQueryFilters()
                                .Where(x => x.UserId == request.UserId)
                                .OrderByDescending(x => x.CreatedAt)
                                .Select(x => (DateTime?)x.CreatedAt)
                                .FirstOrDefaultAsync(cancellationToken);

            return RequestResponse<DateTime?>.OK(lastCreatedAt);
        }
    }
}
