using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Data;

namespace exam_system.Features.Identity.ForgotPassword.Orchestrators
{
    public class ResetPasswordOrchestrator : IRequestHandler<ResetPasswordCommand, RequestResponse<bool>>
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        public ResetPasswordOrchestrator
        (
         IMediator mediator,
         IUnitOfWork unitOfWork,
         UserManager<ApplicationUser> userManager
        )
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }
        public async Task<RequestResponse<bool>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            if (request.NewPassword != request.ConfirmPassword)
            {
                return RequestResponse<bool>.Fail(
                    400,
                    new Dictionary<string, string[]>
                    {
                        ["ResetPassword"] = ["Password and confirmation password do not match."]
                    }
                );
            }
            await using var transaction = await _unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);

            try
            {
                // 1. Validate custom reset token
                var validationResponse = await _mediator.Send(
                    new ValidatePasswordResetTokenCommand(request.Token),
                    cancellationToken
                );

                if (!validationResponse.Success)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return RequestResponse<bool>.Fail(
                        validationResponse.StatusCode,
                        validationResponse.Errors
                    );
                }

                var tokenData = validationResponse.Data;

                // 2. Get user
                var user = await _userManager.FindByIdAsync(
                    tokenData!.UserId.ToString()
                );

                if (user is null)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return RequestResponse<bool>.Fail(
                        400,
                        new Dictionary<string, string[]>
                        {
                            ["User"] = ["User not found."]
                        }
                    );
                }

                // 3. Generate Identity reset token internally
                var identityToken = await _userManager.GeneratePasswordResetTokenAsync(user);

                // 4. Change password
                var passwordResult = await _userManager.ResetPasswordAsync(
                    user,
                    identityToken,
                    request.NewPassword
                );

                if (!passwordResult.Succeeded)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    var errors = passwordResult.Errors
                        .GroupBy(error => error.Code)
                        .ToDictionary(
                            group => group.Key,
                            group => group.Select(error => error.Description).ToArray()
                        );

                    return RequestResponse<bool>.Fail(400, errors);
                }

                // 5. Consume custom reset token
                var consumeResponse = await _mediator.Send(
                    new ConsumePasswordResetTokenCommand(tokenData.TokenId),
                    cancellationToken
                );

                if (!consumeResponse.Success)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return RequestResponse<bool>.Fail(
                        consumeResponse.StatusCode,
                        consumeResponse.Errors
                    );
                }

                // 6. Revoke all user's refresh tokens
                var revokeResponse = await _mediator.Send(
                    new RevokeAllUserRefreshTokensCommand(user.Id),
                    cancellationToken
                );

                if (!revokeResponse.Success)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return RequestResponse<bool>.Fail(
                        revokeResponse.StatusCode,
                        revokeResponse.Errors
                    );
                }

                // 7. Save changes and commit
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return RequestResponse<bool>.OK(true);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
