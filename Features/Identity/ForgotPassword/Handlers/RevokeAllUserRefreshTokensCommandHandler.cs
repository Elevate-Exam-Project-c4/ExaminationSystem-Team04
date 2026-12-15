using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class RevokeAllUserRefreshTokensCommandHandler : IRequestHandler<RevokeAllUserRefreshTokensCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<RefreshTokenEntity, int> _refreshTokenRepository;

        public RevokeAllUserRefreshTokensCommandHandler(
            IGenericRepository<RefreshTokenEntity, int> refreshTokenRepository)
        {
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<RequestResponse<bool>> Handle(RevokeAllUserRefreshTokensCommand request, CancellationToken cancellationToken)
        {
            var refreshTokens = await _refreshTokenRepository
                                .GetAll()
                                .Where(x => x.UserId == request.UserId && !x.IsRevoked)
                                .ToListAsync(cancellationToken);

            foreach (var token in refreshTokens)
            {
                token.IsRevoked = true;
                token.UpdatedAt = DateTime.UtcNow;

                _refreshTokenRepository.Update(token);
            }

            return RequestResponse<bool>.OK(true);
        }
    }
}
