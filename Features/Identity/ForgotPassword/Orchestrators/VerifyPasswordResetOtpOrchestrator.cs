
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace exam_system.Features.Identity.ForgotPassword.Orchestrators
{
    public class VerifyPasswordResetOtpOrchestrator
        : IRequestHandler<VerifyPasswordResetOtpCommand, RequestResponse<string>>
    {
        private readonly IMediator _mediator;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public VerifyPasswordResetOtpOrchestrator(
            IMediator mediator,
            UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse<string>> Handle(VerifyPasswordResetOtpCommand request,CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null)
            {
                return RequestResponse<string>.Fail(
                    400,
                    new Dictionary<string, string[]>
                    {
                        ["Email"] = ["Invalid verification request."]
                    });
            }

            await using var transaction = await _unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);
            try
            {
                var validationResponse = await _mediator.Send(
                    new ValidatePasswordResetOtpCommand(
                        user.Id,
                        request.Email,
                        request.Otp),
                    cancellationToken);

                if (!validationResponse.Success)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return RequestResponse<string>.Fail(
                        validationResponse.StatusCode,
                        validationResponse.Errors);
                }

                if (!validationResponse.Data)
                {
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    return RequestResponse<string>.Fail(
                        400,
                        new Dictionary<string, string[]>
                        {
                            ["Otp"] = ["Invalid verification code."]
                        });
                }

                var invalidateResponse = await _mediator.Send(
                    new InvalidatePasswordResetTokensCommand
                    (
                        user.Id
                    ),
                    cancellationToken);

                if (!invalidateResponse.Success)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return RequestResponse<string>.Fail(
                        invalidateResponse.StatusCode,
                        invalidateResponse.Errors);
                }

                var rawToken = Convert.ToBase64String(
                    RandomNumberGenerator.GetBytes(64));

                var tokenHash = Convert.ToBase64String(
                    SHA256.HashData(
                        Encoding.UTF8.GetBytes(rawToken)));

                var createTokenResponse = await _mediator.Send(
                      new CreatePasswordResetTokenCommand(
                          user.Id,
                          tokenHash,
                          DateTime.UtcNow.AddMinutes(15)),
                      cancellationToken);

                if (!createTokenResponse.Success)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return RequestResponse<string>.Fail(
                        createTokenResponse.StatusCode,
                        createTokenResponse.Errors);
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return RequestResponse<string>.OK(rawToken);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
