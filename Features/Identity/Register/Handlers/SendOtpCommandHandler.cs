using exam_system.Common.Exceptions;
using exam_system.Common.Interfaces.SendOTPInterfaces;
using exam_system.Common.Settings;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace exam_system.Features.Identity.Register.Handlers
{
    public class SendOtpCommandHandler : IRequestHandler<SendOtpCommand, RequestResponse<IssuedOtpDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGenericRepository<OtpCode, int> _otpRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOtpService _otpService;
        private readonly IEmailService _emailService;
        private readonly IOptions<OtpSettings> _otpSettings;

        public SendOtpCommandHandler(
            UserManager<ApplicationUser> userManager,
            IGenericRepository<OtpCode, int> otpRepository,
            IUnitOfWork unitOfWork,
            IOtpService otpService,
            IOptions<OtpSettings> otpSettings)
        {
            _userManager = userManager;
            _otpRepository = otpRepository;
            _unitOfWork = unitOfWork;
            _otpService = otpService;
            _otpSettings = otpSettings;
        }

        public async Task<RequestResponse<IssuedOtpDto>> Handle(SendOtpCommand request, CancellationToken cancellationToken)
        {
            // 1. Find user
            var user = await _userManager.FindByIdAsync(
                request.UserId.ToString());

            if (user is null)
            {
                return RequestResponse<IssuedOtpDto>.Fail(
                    404,
                    new Dictionary<string, string[]>
                    {
                        ["User"] = ["User not found."]
                    });
            }
            // 2. Validate email
            if (string.IsNullOrWhiteSpace(user.Email) ||
                !string.Equals(
                    user.Email,
                    request.Email,
                    StringComparison.OrdinalIgnoreCase))
            {
                return RequestResponse<IssuedOtpDto>.Fail(
                    400,
                    new Dictionary<string, string[]>
                    {
                        ["Email"] = ["Email does not match the user account."]
                    });
            }
            // 4. Generate OTP
            var otp = _otpService.GenerateOtp();

            // 5. Hash OTP
            var codeHash = _otpService.HashOtp(request.Email , otp);

            // 6. Create OTP entity
            var otpCode = new OtpCode
            {
                Email = user.Email,
                CodeHash = codeHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_otpSettings.Value.ExpirationMinutes),
                CreatedAt = DateTime.UtcNow,
                IsUsed = false,
                AttemptCount = 0,
                IsResend = false,
                IsDeleted = false
            };
            // 7. Save OTP before sending email
            await _otpRepository.AddAsync(otpCode);
            await _unitOfWork.SaveChangesAsync();

            var issuedOtp = new IssuedOtpDto(
                user.Email,
                user.FullName,
                otp
            );

            return RequestResponse<IssuedOtpDto>.OK(issuedOtp);
        }
    }
}
