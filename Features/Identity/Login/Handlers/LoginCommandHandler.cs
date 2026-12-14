using Azure.Core;
using exam_system.Common.Interfaces;
using exam_system.Common.Interfaces.JWTService;
using exam_system.Domain.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.Login.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Identity;
using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;
namespace exam_system.Features.Identity.Login.Handlers
{

    public class LoginCommandHandler : IRequestHandler<LoginCommand, RequestResponse<LoginResult>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly IGenericRepository<RefreshTokenEntity, int> _refreshTokenRepository;
        private readonly ILogger<LoginCommandHandler> _logger;

        public LoginCommandHandler
        (
             UserManager<ApplicationUser> userManager,
             IUnitOfWork unitOfWork,
             IJwtService jwtService,
             IRefreshTokenService refreshTokenService,
            IGenericRepository<RefreshTokenEntity, int> refreshTokenRepository,
             ILogger<LoginCommandHandler> logger
        )
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
            _refreshTokenService = refreshTokenService;
            _refreshTokenRepository = refreshTokenRepository;
            _logger = logger;
        }
        public async Task<RequestResponse<LoginResult>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var email = request.Email.Trim();

            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
            {
                return RequestResponse<LoginResult>.Fail(
                    StatusCodes.Status401Unauthorized,
                    new Dictionary<string, string[]>
                    {
                        ["Login"] = ["Invalid email or password."]
                    });
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                return RequestResponse<LoginResult>.Fail(
                    StatusCodes.Status423Locked,
                    new Dictionary<string, string[]>
                    {
                        ["Login"] = ["Your account is temporarily locked. Please try again later."]
                    });
            }
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!isPasswordValid)
            {
                var failedResult = await _userManager.AccessFailedAsync(user);

                if (!failedResult.Succeeded)
                {
                    var errorCodes = string.Join(
                        ", ",
                        failedResult.Errors.Select(e => e.Code));

                    _logger.LogError(
                        "Failed to persist login failure count for user {UserId}. Errors: {ErrorCodes}",
                        user.Id,
                        errorCodes);

                    return RequestResponse<LoginResult>.Fail(
                        StatusCodes.Status500InternalServerError,
                        new Dictionary<string, string[]>
                        {
                            ["Login"] = ["An error occurred while processing your login."]
                        });
                }
                return RequestResponse<LoginResult>.Fail(
                    StatusCodes.Status401Unauthorized,
                    new Dictionary<string, string[]>
                    {
                        ["Login"] = ["Invalid email or password."]
                    });
            }
            // Check email verification.
            if (!user.EmailConfirmed)
            {
                return RequestResponse<LoginResult>.Fail(
                    StatusCodes.Status403Forbidden,
                    new Dictionary<string, string[]>
                    {
                        ["Email"] = ["Please verify your email before logging in."]
                    });
            }
            // Check account status.
            if (user.AccountStatus != AccountStatus.Active)
            {
                return RequestResponse<LoginResult>.Fail(
                    StatusCodes.Status403Forbidden,
                    new Dictionary<string, string[]>
                    {
                        ["AccountStatus"] = ["Your account is not active."]
                    });
            }
            await using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                // Reset failed attempts after correct password.
                var resetResult = await _userManager.ResetAccessFailedCountAsync(user);

                if (!resetResult.Succeeded)
                {
                    return RequestResponse<LoginResult>.Fail(
                        StatusCodes.Status500InternalServerError,
                        new Dictionary<string, string[]>
                        {
                            ["Login"] = ["An error occurred while processing your login."]
                        });
                }
                user.LastActivityAt = DateTime.UtcNow;
                user.UpdatedAt = DateTime.UtcNow;

                var refreshTokenEntity = CreateRefreshToken(user.Id,out var rawRefreshToken);
                await _refreshTokenRepository.AddAsync(refreshTokenEntity,cancellationToken);
                var accessToken = _jwtService.GenerateAccessToken(user);
             
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                var response = new LoginResult
                {
                    AccessToken = accessToken,
                    RefreshToken = rawRefreshToken,
                    RefreshTokenExpiresAt = refreshTokenEntity.ExpiresAt,
                    Name = user.FullName,
                    Role = user.Role.ToString()
                };
                return RequestResponse<LoginResult>.OK(response);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }

        }

        private RefreshTokenEntity CreateRefreshToken(Guid userId, out string rawToken)
        {
            var now = DateTime.UtcNow;
            rawToken = _refreshTokenService.GenerateToken();

            return new RefreshTokenEntity
            {
                UserId = userId,
                TokenHash = _refreshTokenService.HashToken(rawToken),
                ExpiresAt = _refreshTokenService.GetExpirationDate(),
                IsUsed = false,
                IsRevoked = false,
                CreatedAt = now,
                UpdatedAt = now
            };
        }
    }
}
