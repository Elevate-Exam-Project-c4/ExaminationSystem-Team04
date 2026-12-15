using exam_system.Common.Interfaces;
using exam_system.Features.Identity.Logout.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;

namespace exam_system.Features.Identity.Logout.Handlers
{
    public class LogoutCommandHandler : IRequestHandler<LogoutCommand , RequestResponse<bool>>
    {
        private readonly IGenericRepository<RefreshTokenEntity, int> _refreshTokenRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRefreshTokenService _refreshTokenService;

        public LogoutCommandHandler
        (
            IGenericRepository<RefreshTokenEntity , int> refreshTokenRepository,
            IUnitOfWork unitOfWork,
            IRefreshTokenService refreshTokenService
        )
        {
            _refreshTokenRepository = refreshTokenRepository;
            _unitOfWork = unitOfWork;
            _refreshTokenService = refreshTokenService;
        }

        public async Task<RequestResponse<bool>> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            var tokenHash = _refreshTokenService.HashToken(request.refreshToken);
            var storedToken = await _refreshTokenRepository
                                    .GetAll()
                                    .FirstOrDefaultAsync
                                    (
                                        x => x.TokenHash == tokenHash && !x.IsDeleted,
                                        cancellationToken
                                    );

            if (storedToken is null ||
                storedToken.IsUsed ||
                storedToken.IsRevoked||
                storedToken.ExpiresAt <= DateTime.UtcNow)
            {
                return RequestResponse<bool>.OK(true);
            }

            storedToken.IsRevoked = true;
            storedToken.UpdatedAt = DateTime.UtcNow;

            _refreshTokenRepository.Update(storedToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse<bool>.OK(true);
        }
    }
}
