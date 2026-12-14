
using System.Data;
using System.Threading.RateLimiting;
using exam_system.Common.Enums;
using exam_system.Common.Exceptions;
using exam_system.Common.Interfaces.SendOTPInterfaces;
using exam_system.Common.Settings;
using exam_system.Domain.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ResendVerificationOtp.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace exam_system.Features.Identity.ResendVerificationOtp.Handlers
{
    public class ResendOtpCommandHandler
        : IRequestHandler<ResendOtpCommand, RequestResponse<bool>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGenericRepository<OtpCode, int> _otpRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOtpService _otpService;
        private readonly IEmailService _emailService;
        private readonly IOptions<OtpSettings> _otpSettings;
        private readonly ILogger<ResendOtpCommandHandler> _logger;

        public ResendOtpCommandHandler(
            UserManager<ApplicationUser> userManager,
            IGenericRepository<OtpCode, int> otpRepository,
            IUnitOfWork unitOfWork,
            IOtpService otpService,
            IEmailService emailService,
            IOptions<OtpSettings> otpSettings,
            ILogger<ResendOtpCommandHandler> logger)
        {
            _userManager = userManager;
            _otpRepository = otpRepository;
            _unitOfWork = unitOfWork;
            _otpService = otpService;
            _emailService = emailService;
            _otpSettings = otpSettings;
            _logger = logger;
        }

        public async Task<RequestResponse<bool>> Handle(
            ResendOtpCommand request,
            CancellationToken cancellationToken)
        {
            var normalizedEmail = request.Email.Trim();
            var user = await _userManager.FindByEmailAsync(normalizedEmail);
            if (user is null)
            {
                return RequestResponse<bool>.OK(true);
            }
            if (user.EmailConfirmed)
            {
                return RequestResponse<bool>.Fail(
                    StatusCodes.Status400BadRequest,
                    new Dictionary<string, string[]>
                    {
                        ["Email"] = ["Email is already verified."]
                    });
            }
            if (user.AccountStatus != AccountStatus.Pending ||
                user.Role != UserRole.Student)
            {
                return RequestResponse<bool>.Fail(
                    StatusCodes.Status400BadRequest,
                    new Dictionary<string, string[]>
                    {
                        ["Account"] = ["Account is not eligible for email verification."]
                    });
            }
            string otp;
            await using var transaction =await _unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);
            try
            {
                var now = DateTime.UtcNow;
                var oneHourAgo = now.AddHours(-1);
                // Count all resend records in the rolling one-hour window.
                // Deleted records are intentionally included because they still represent resend attempts.
                var resendCount = await _otpRepository.GetAll()
                    .CountAsync(
                        code =>
                            code.Email == user.Email &&
                            code.IsResend &&
                            code.CreatedAt > oneHourAgo,
                        cancellationToken);
                // Reject the fourth resend request within the rolling one-hour window.
                if (resendCount >= 3)
                {
                    // Find the oldest resend request that is still inside the rolling window.
                    var oldestResend = await _otpRepository.GetAll()
                        .Where(code =>
                            code.Email == user.Email &&
                            code.IsResend &&
                            code.CreatedAt > oneHourAgo)
                        .OrderBy(code => code.CreatedAt)
                        .Select(code => code.CreatedAt)
                        .FirstAsync(cancellationToken);
                    // Calculate the remaining time until another resend is allowed.
                    var retryAfter = oldestResend.AddHours(1) - now;
                    var retryAfterSeconds = Math.Max(
                            1,
                            (int)Math.Ceiling(retryAfter.TotalSeconds)
                        );
                    await transaction.RollbackAsync(CancellationToken.None);

                    return RequestResponse<bool>.Fail(
                        StatusCodes.Status429TooManyRequests,
                        new Dictionary<string, string[]>
                        {
                            ["Email"] =
                            [
                                "You have exceeded the maximum number of OTP resend requests."
                            ],
                            ["RetryAfterSeconds"] =
                            [
                                retryAfterSeconds.ToString()
                            ]
                        });
                }
                // Invalidate all previous active OTP codes for this user's email.
                var previousOtps = await _otpRepository.GetAll()
                    .Where(code =>
                        code.Email == user.Email &&
                        !code.IsDeleted &&
                        !code.IsUsed)
                    .ToListAsync(cancellationToken);

                foreach (var previousOtp in previousOtps)
                {
                    previousOtp.IsDeleted = true;
                    previousOtp.DeletedAt = now;
                    previousOtp.UpdatedAt = now;

                    _otpRepository.Update(previousOtp);
                }

                otp = _otpService.GenerateOtp();
                var otpHash = _otpService.HashOtp(user.Email!, otp);
                var newOtp = new OtpCode
                {
                    Email = user.Email!,
                    CodeHash = otpHash,
                    CreatedAt = now,
                    ExpiresAt = now.AddMinutes(
                        _otpSettings.Value.ExpirationMinutes),
                    IsUsed = false,
                    IsResend = true,
                    AttemptCount = 0,
                    IsDeleted = false
                };

                await _otpRepository.AddAsync(newOtp, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
            // Send the new OTP after the database transaction has been committed.
            var subject = "Verify Your Email";

            var body = $"""
                Hello {user.FullName},

                Your new verification code is: {otp}

                This code will expire in {_otpSettings.Value.ExpirationMinutes} minutes.

                If you did not request this code, please ignore this email.
                """;
            try
            {
                await _emailService.SendEmailAsync(user.Email!,subject,body,cancellationToken);
            }
            catch (EmailSendingException ex)
            {
                // Keep the saved OTP and invalidated old codes even if email delivery fails.
                _logger.LogError(ex,"Failed to send verification OTP to user {UserId}",user.Id);

                return RequestResponse<bool>.Fail(
                    StatusCodes.Status500InternalServerError,
                    new Dictionary<string, string[]>
                    {
                        ["Email"] =
                        [
                            "Failed to send verification email. Please try again later."
                        ]
                    });
            }

            return RequestResponse<bool>.OK(true);
        }
    }
}
