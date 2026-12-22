using exam_system.Common.Interfaces;
using exam_system.Common.Interfaces.JWTService;
using exam_system.Domain.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Identity.RefreshToken.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;
using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;
namespace exam_system.Features.Identity.RefreshToken.Handlers
{
    public class RefreshTokenCommandHandler: IRequestHandler<RefreshTokenCommand, RequestResponse<RefreshTokenResult>>
    {
        private readonly IGenericRepository<RefreshTokenEntity, int> _refreshTokenRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly IJwtService _jwtService;
        private readonly UserManager<ApplicationUser> _userManager;

        public RefreshTokenCommandHandler(
            IGenericRepository<RefreshTokenEntity, int> refreshTokenRepository,
            IUnitOfWork unitOfWork,
            IRefreshTokenService refreshTokenService,
            IJwtService jwtService,
            UserManager<ApplicationUser> userManager)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _unitOfWork = unitOfWork;
            _refreshTokenService = refreshTokenService;
            _jwtService = jwtService;
            _userManager = userManager;
        }

        public async Task<RequestResponse<RefreshTokenResult>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

            try
            {
                var tokenHash = _refreshTokenService.HashToken(request.RefreshToken);

                var storedToken = await _refreshTokenRepository
                    .GetAll()
                    .FirstOrDefaultAsync(
                        x => x.TokenHash == tokenHash && !x.IsDeleted,
                        cancellationToken);

                if (storedToken is null)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return RequestResponse<RefreshTokenResult>.Fail( 
                    401,
                    new Dictionary<string, string[]>
                    {
                        ["RefreshToken"] = ["Invalid refresh token."]
                    });
                }

                var now = DateTime.UtcNow;

                if (storedToken.ExpiresAt <= now ||
                    storedToken.IsUsed ||
                    storedToken.IsRevoked)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return RequestResponse<RefreshTokenResult>.Fail(
                        401,
                        new Dictionary<string, string[]>
                        {
                            ["RefreshToken"] = ["Invalid refresh token."]
                        });
                }

                var user = await _userManager.FindByIdAsync(storedToken.UserId.ToString());

                if (user is null ||
                    !user.EmailConfirmed ||
                    user.AccountStatus != AccountStatus.Active)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return RequestResponse<RefreshTokenResult>.Fail(
                        401,
                        new Dictionary<string, string[]>
                        {
                            ["RefreshToken"] = ["Invalid refresh token."]
                        });
                }

                // Mark old refresh token as used
                storedToken.IsUsed = true;
                storedToken.UpdatedAt = DateTime.UtcNow;

                _refreshTokenRepository.Update(storedToken);

                // Generate new refresh token
                var newRawToken = _refreshTokenService.GenerateToken();

                var newRefreshToken = new RefreshTokenEntity
                {
                    UserId = user.Id,
                    TokenHash = _refreshTokenService.HashToken(newRawToken),
                    ExpiresAt = _refreshTokenService.GetExpirationDate(),
                    IsUsed = false,
                    IsRevoked = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _refreshTokenRepository.AddAsync(newRefreshToken,cancellationToken);

                var accessToken = _jwtService.GenerateAccessToken(user);

                // Update user activity after successful refresh validation and rotation
                user.LastActivityAt = now;
                user.UpdatedAt = now;

                var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);

                if (saveResult <= 0)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return RequestResponse<RefreshTokenResult>.Fail(
                        500,
                        new Dictionary<string, string[]>
                        {
                            ["RefreshToken"] = ["Failed to refresh token."]
                        });
                }

                await transaction.CommitAsync(cancellationToken);

                return RequestResponse<RefreshTokenResult>.OK(
                       new RefreshTokenResult
                       {
                           AccessToken = accessToken,
                           RefreshToken = newRawToken,
                           RefreshTokenExpiresAt = newRefreshToken.ExpiresAt
                       });

            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
