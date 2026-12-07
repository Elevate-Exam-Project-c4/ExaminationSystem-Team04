using exam_system.Common.Interfaces.SendOTPInterfaces;
using exam_system.Domain.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.VerifyEmailOtp.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Cryptography;

namespace exam_system.Features.Identity.VerifyEmailOtp.Handlers
{
    public class VerifyOtpCommandHandler : IRequestHandler<VerifyOtpCommand, RequestResponse<bool>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGenericRepository<OtpCode, int> _otpRepository;
        private readonly IOtpService _otpService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _context;

        public VerifyOtpCommandHandler(
            UserManager<ApplicationUser> userManager,
            IGenericRepository<OtpCode, int> otpRepository,
            IOtpService otpService,
            IUnitOfWork unitOfWork,
            AppDbContext context)
        {
            _userManager = userManager;
            _otpRepository = otpRepository;
            _otpService = otpService;
            _unitOfWork = unitOfWork;
            _context = context;
        }



        public async Task<RequestResponse<bool>> Handle(VerifyOtpCommand request,CancellationToken cancellationToken)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);
            try
            {
                // 1. Find User
                var normalizedEmail = request.Email.Trim().ToUpperInvariant();

                var user = await _userManager.FindByEmailAsync(normalizedEmail);

                if (user is null || user.IsDeleted)
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    return RequestResponse<bool>.Fail(404,
                        new Dictionary<string, string[]>
                        {
                            ["User"] = ["User not found."]
                        });
                }

                // 2. Check whether email is already verified
                if (user.EmailConfirmed)
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    return RequestResponse<bool>.Fail(400,
                        new Dictionary<string, string[]>
                        {
                            ["Email"] = ["Email is already verified."]
                        });
                }

                // 3. Check account status
                if (user.AccountStatus != AccountStatus.Pending)
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    return RequestResponse<bool>.Fail(400,
                        new Dictionary<string, string[]>
                        {
                            ["Account"] = ["Account cannot be activated."]
                        });
                }

                // 4. Get latest OTP
                var latestOtp = await _otpRepository.GetAll()
                    .Where(x => x.Email == user.Email && !x.IsDeleted)
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (latestOtp is null)
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    return RequestResponse<bool>.Fail(404,
                        new Dictionary<string, string[]>
                        {
                            ["Otp"] = ["Verification code not found."]
                        });
                }

                // 5. Check whether OTP was already used
                if (latestOtp.IsUsed)
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    return RequestResponse<bool>.Fail(400,
                        new Dictionary<string, string[]>
                        {
                            ["Otp"] = ["Verification code has already been used."]
                        });
                }

                // 6. Check OTP expiration
                if (latestOtp.ExpiresAt <= DateTime.UtcNow)
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    return RequestResponse<bool>.Fail(400,
                        new Dictionary<string, string[]>
                        {
                            ["Otp"] = ["Verification code has expired."]
                        });
                }

                // 7. Check OTP lock
                if (latestOtp.AttemptCount >= 5)
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    return RequestResponse<bool>.Fail(400,
                        new Dictionary<string, string[]>
                        {
                            ["Otp"] = ["Verification code is locked. Please request a new code."]
                        });
                }

                // 8. Hash submitted OTP
                var submittedHash = _otpService.HashOtp(user.Email!, request.Otp);

                var submittedHashBytes = Convert.FromHexString(submittedHash);
                var storedHashBytes = Convert.FromHexString(latestOtp.CodeHash);

                var isValidOtp = CryptographicOperations.FixedTimeEquals(
                    submittedHashBytes,
                    storedHashBytes);

                // 9. Handle invalid OTP
                if (!isValidOtp)
                {
                    latestOtp.AttemptCount++;
                    latestOtp.UpdatedAt = DateTime.UtcNow;

                    await _unitOfWork.SaveChangesAsync(cancellationToken);

                    await transaction.CommitAsync(cancellationToken);

                    return RequestResponse<bool>.Fail(400,
                        new Dictionary<string, string[]>
                        {
                            ["Otp"] = latestOtp.AttemptCount >= 5
                                ? ["Verification code is locked. Please request a new code."]
                                : ["Invalid verification code."]
                        });
                }

                // 10. Activate User
                user.EmailConfirmed = true;
                user.AccountStatus = AccountStatus.Active;
                user.UpdatedAt = DateTime.UtcNow;

                // 11. Mark OTP as used
                latestOtp.IsUsed = true;
                latestOtp.UpdatedAt = DateTime.UtcNow;

                var updateResult = await _userManager.UpdateAsync(user);

                if (!updateResult.Succeeded)
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    return RequestResponse<bool>.Fail(400,
                        new Dictionary<string, string[]>
                        {
                            ["User"] = updateResult.Errors
                                .Select(e => e.Description)
                                .ToArray()
                        });
                }

                // 12. Save and commit
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return RequestResponse<bool>.OK(true);
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
        }


    }
}
