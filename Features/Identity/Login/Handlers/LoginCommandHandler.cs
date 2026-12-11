using exam_system.Common.Interfaces.JWTService;
using exam_system.Domain.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.Login.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.Login.Handlers
{

    public class LoginCommandHandler : IRequestHandler<LoginCommand, RequestResponse<LoginResponseDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;
        public LoginCommandHandler
        (
             UserManager<ApplicationUser> userManager,
             IUnitOfWork unitOfWork,
             IJwtService jwtService
        )
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
        }
        public async Task<RequestResponse<LoginResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var email = request.Email.Trim();

            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
            {
                return RequestResponse<LoginResponseDto>.Fail(
                    StatusCodes.Status401Unauthorized,
                    new Dictionary<string, string[]>
                    {
                        ["Login"] = ["Invalid email or password."]
                    });
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                return RequestResponse<LoginResponseDto>.Fail(
                    StatusCodes.Status423Locked,
                    new Dictionary<string, string[]>
                    {
                        ["Login"] = ["Your account is temporarily locked. Please try again later."]
                    });
            }
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!isPasswordValid)
            {
                await _userManager.AccessFailedAsync(user);

                return RequestResponse<LoginResponseDto>.Fail(
                    StatusCodes.Status401Unauthorized,
                    new Dictionary<string, string[]>
                    {
                        ["Login"] = ["Invalid email or password."]
                    });
            }
            // Reset failed attempts after correct password.
            var resetResult = await _userManager.ResetAccessFailedCountAsync(user);

            if (!resetResult.Succeeded)
            {
                return RequestResponse<LoginResponseDto>.Fail(
                    StatusCodes.Status500InternalServerError,
                    new Dictionary<string, string[]>
                    {
                        ["Login"] = ["An error occurred while processing your login."]
                    });
            }
            // Check email verification.
            if (!user.EmailConfirmed)
            {
                return RequestResponse<LoginResponseDto>.Fail(
                    StatusCodes.Status403Forbidden,
                    new Dictionary<string, string[]>
                    {
                        ["Email"] = ["Please verify your email before logging in."]
                    });
            }
            // Check account status.
            if (user.AccountStatus != AccountStatus.Active)
            {
                return RequestResponse<LoginResponseDto>.Fail(
                    StatusCodes.Status403Forbidden,
                    new Dictionary<string, string[]>
                    {
                        ["AccountStatus"] = ["Your account is not active."]
                    });
            }
            user.LastActivityAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var token = _jwtService.GenerateAccessToken(user);

            var response = new LoginResponseDto
            {
                Token = token,
                Name = user.FullName,
                Role = user.Role.ToString()
            };

            return RequestResponse<LoginResponseDto>.OK(response);
        }
    }
}
