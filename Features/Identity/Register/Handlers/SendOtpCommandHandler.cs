using exam_system.Common.Exceptions;
using exam_system.Common.Interfaces.SendOTPInterfaces;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.Register.Handlers
{
    public class SendOtpCommandHandler : IRequestHandler<SendOtpCommand, RequestResponse<SendOtpResult>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGenericRepository<OtpCode, int> _otpRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOtpService _otpService;
        private readonly IEmailService _emailService;

        public SendOtpCommandHandler(
            UserManager<ApplicationUser> userManager,
            IGenericRepository<OtpCode, int> otpRepository,
            IUnitOfWork unitOfWork,
            IOtpService otpService,
            IEmailService emailService)
        {
            _userManager = userManager;
            _otpRepository = otpRepository;
            _unitOfWork = unitOfWork;
            _otpService = otpService;
            _emailService = emailService;
        }

        public async Task<RequestResponse<SendOtpResult>> Handle(SendOtpCommand request, CancellationToken cancellationToken)
        {
            // 1. Find user
            var user = await _userManager.FindByIdAsync(
                request.UserId.ToString());

            if (user is null)
            {
                return RequestResponse<SendOtpResult>.Fail(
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
                return RequestResponse<SendOtpResult>.Fail(
                    400,
                    new Dictionary<string, string[]>
                    {
                        ["Email"] = ["Email does not match the user account."]
                    });
            }
            // 4. Generate OTP
            var otp = _otpService.GenerateOtp();

            // 5. Hash OTP
            var codeHash = _otpService.HashOtp(otp);

            // 6. Create OTP entity
            var otpCode = new OtpCode
            {
                Email = user.Email,
                CodeHash = codeHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false,
                AttemptCount = 0,
                IsResend = false,
                IsDeleted = false
            };
            // 7. Save OTP before sending email
            await _otpRepository.AddAsync(otpCode);
            await _unitOfWork.SaveChangesAsync();

            // 8. Send OTP email
            try
            {
                await _emailService.SendEmailAsync(
                    user.Email,
                    "Examination System - Email Verification",
                    $"""
                     Hello {user.FullName},
                     
                     Your verification code is: {otp}
                     
                     This code will expire in 10 minutes.
                     
                     If you did not request this code, please ignore this email.
                     """,
                    cancellationToken);

                return RequestResponse<SendOtpResult>.OK(
                    new SendOtpResult(true),
                    200);
            }
            catch (EmailSendingException)
            {
                // OTP is already saved.
                // User account remains Pending.
                return RequestResponse<SendOtpResult>.OK(
                    new SendOtpResult(false),
                    200);
            }
        }
    }
}
