using exam_system.Common.Interfaces.SendOTPInterfaces;
using exam_system.Common.Settings;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.Extensions.Options;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class CreatePasswordResetCodeCommandHandler : IRequestHandler<CreatePasswordResetCodeCommand, RequestResponse<string>>
    {
        private readonly IGenericRepository<PasswordResetCode, int> _passwordResetCodeRepository;
        private readonly IOtpService _otpService;
        private readonly IOptions<OtpSettings> _otpSettings;
        public CreatePasswordResetCodeCommandHandler
        (
                IGenericRepository<PasswordResetCode, int> passwordResetCodeRepository,
                IOtpService otpService,
                IOptions<OtpSettings> otpSettings
        )
        {
            _passwordResetCodeRepository = passwordResetCodeRepository;
            _otpService = otpService;
            _otpSettings = otpSettings;
        }
        public async Task<RequestResponse<string>> Handle(CreatePasswordResetCodeCommand request, CancellationToken cancellationToken)
        {
            var otp = _otpService.GenerateOtp();

            var code = new PasswordResetCode
            {
                UserId = request.UserId,
                CodeHash = _otpService.HashOtp(request.Email, otp),
                ExpiresAt = DateTime.UtcNow.AddMinutes(_otpSettings.Value.ExpirationMinutes),
                AttemptCount = 0,
                IsUsed = false,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            await _passwordResetCodeRepository.AddAsync(code,cancellationToken);
            return RequestResponse<string>.OK(otp);
        }
    }
}
