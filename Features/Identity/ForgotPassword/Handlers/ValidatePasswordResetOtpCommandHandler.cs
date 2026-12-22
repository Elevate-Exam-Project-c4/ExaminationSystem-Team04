using exam_system.Common.Interfaces.SendOTPInterfaces;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class ValidatePasswordResetOtpCommandHandler : IRequestHandler<ValidatePasswordResetOtpCommand , RequestResponse<bool>>
    {
        private readonly IOtpService _otpService;
        private readonly IGenericRepository<PasswordResetCode, int> _passwordResetCodeRepository;

        public ValidatePasswordResetOtpCommandHandler
        (
        IGenericRepository<PasswordResetCode, int> passwordResetCodeRepository,
        IOtpService otpService
        )
        {
            _passwordResetCodeRepository = passwordResetCodeRepository;
            _otpService = otpService;
        }

        public async Task<RequestResponse<bool>> Handle(ValidatePasswordResetOtpCommand request, CancellationToken cancellationToken)
        {
            var resetCode = await _passwordResetCodeRepository
                             .GetAll()
                             .Where(x =>
                                 x.UserId == request.UserId &&
                                 !x.IsUsed &&
                                 !x.IsDeleted)
                             .OrderByDescending(x => x.CreatedAt)
                             .FirstOrDefaultAsync(cancellationToken);

            if (resetCode is null)
            {
                return RequestResponse<bool>.Fail(
                    400,
                    new Dictionary<string, string[]>
                    {
                        ["Otp"] = ["Invalid verification code."]
                    });
            }

            if (resetCode.ExpiresAt <= DateTime.UtcNow)
            {
                return RequestResponse<bool>.Fail(
                    400,
                    new Dictionary<string, string[]>
                    {
                        ["Otp"] = ["Verification code has expired."]
                    });
            }

            if (resetCode.AttemptCount >= 5)
            {
                resetCode.IsUsed = true;
                resetCode.UpdatedAt = DateTime.UtcNow;

                _passwordResetCodeRepository.Update(resetCode);

                return RequestResponse<bool>.Fail(
                    400,
                    new Dictionary<string, string[]>
                    {
                        ["Otp"] = ["Maximum verification attempts exceeded."]
                    });
            }

            var inputOtpHash = _otpService.HashOtp(request.Email,request.Otp);

            if (resetCode.CodeHash != inputOtpHash)
            {
                resetCode.AttemptCount++;
                resetCode.UpdatedAt = DateTime.UtcNow;

                if (resetCode.AttemptCount >= 5)
                {
                    resetCode.IsUsed = true;
                }

                _passwordResetCodeRepository.Update(resetCode);

                return RequestResponse<bool>.OK(false);
            }

            resetCode.IsUsed = true;
            resetCode.UpdatedAt = DateTime.UtcNow;

            _passwordResetCodeRepository.Update(resetCode);

            return RequestResponse<bool>.OK(true);
        }
    }
}
