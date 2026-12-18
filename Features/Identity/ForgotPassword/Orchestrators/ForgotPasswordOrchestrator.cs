using exam_system.Common.Exceptions;
using exam_system.Common.Interfaces.SendOTPInterfaces;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Data;

namespace exam_system.Features.Identity.ForgotPassword.Orchestrators
{
    public class ForgotPasswordOrchestrator : IRequestHandler<ForgotPasswordCommand, RequestResponse<bool>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMediator _mediator;
        private readonly IEmailService _emailService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ForgotPasswordOrchestrator> _logger;

        public ForgotPasswordOrchestrator(
            UserManager<ApplicationUser> userManager,
            IMediator mediator,
            IEmailService emailService,
            IUnitOfWork unitOfWork,
            ILogger<ForgotPasswordOrchestrator> logger
            )
        {
            _userManager = userManager;
            _mediator = mediator;
            _emailService = emailService;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<RequestResponse<bool>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
            {
                return RequestResponse<bool>.OK(true);
            }
            string otp;
            await using (var transaction = await _unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken))
            {
                try
                {
                    // 1. Check the last OTP creation time.
                    var lastCodeResponse = await _mediator.Send(new GetLastPasswordResetCodeQuery(user.Id),cancellationToken);
                    if (!lastCodeResponse.Success)
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                        return RequestResponse<bool>.OK(true);
                    }

                    var now = DateTime.UtcNow;
                    // 2. Enforce the 30-second cooldown.
                    if (lastCodeResponse.Data.HasValue && now < lastCodeResponse.Data.Value.AddSeconds(30))
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                        return RequestResponse<bool>.OK(true);
                    }

                    // 3. Invalidate previous unused OTP codes.
                    var invalidateCodesResponce = await _mediator.Send(new InvalidatePasswordResetCodesCommand(user.Id), cancellationToken);

                    if (!invalidateCodesResponce.Success)
                    {
                        await transaction.RollbackAsync(CancellationToken.None);

                        return RequestResponse<bool>.Fail(invalidateCodesResponce.StatusCode,invalidateCodesResponce.Errors);
                    }

                    // 4. Invalidate outstanding reset tokens.
                    var invalidateTokensResponse = await _mediator.Send(new InvalidatePasswordResetTokensCommand(user.Id), cancellationToken);

                    if (!invalidateTokensResponse.Success)
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                        return RequestResponse<bool>.Fail(invalidateTokensResponse.StatusCode,invalidateTokensResponse.Errors);
                    }

                    // 5. Create a new password reset OTP.
                    var createCodeResponse = await _mediator.Send(new CreatePasswordResetCodeCommand(user.Id, user.Email!), cancellationToken);

                    if (!createCodeResponse.Success ||
                        string.IsNullOrWhiteSpace(createCodeResponse.Data))
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                        return RequestResponse<bool>.OK(true);
                    }
                    otp = createCodeResponse.Data;

                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    _logger.LogError(
                        ex,
                        "Failed to process forgot password request.");

                    return RequestResponse<bool>.OK(true);
                }

            }
            // 8. Send email outside the database transaction.
            try
            {
                var subject = "Password Reset Verification Code";

                var body = $"""
                        Hello {user.FullName},

                        Your password reset verification code is: {otp}

                        This code expires in 10 minutes.

                        If you did not request a password reset, please ignore this email.
                        """;

                await _emailService.SendEmailAsync(user.Email!,subject,body,cancellationToken);
            }
            catch (EmailSendingException ex)
            {
                _logger.LogError(ex,"Failed to send password reset email.");
            }

            return RequestResponse<bool>.OK(true);
        }
    }
}
