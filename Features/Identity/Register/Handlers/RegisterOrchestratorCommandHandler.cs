using exam_system.Common.Exceptions;
using exam_system.Common.Interfaces.SendOTPInterfaces;
using exam_system.Common.Settings;
using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.Extensions.Options;

namespace exam_system.Features.Identity.Register.Handlers
{
    public class RegisterOrchestratorCommandHandler : IRequestHandler<RegisterOrchestratorCommand, RequestResponse<RegisteredUserResult>>
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly IOptions<OtpSettings> _otpSettings;
        private readonly ILogger<RegisterOrchestratorCommandHandler> _logger;
        public RegisterOrchestratorCommandHandler(
            IMediator mediator , 
            IUnitOfWork unitOfWork, 
            IEmailService emailService,
            IOptions<OtpSettings> otpSettings,
            ILogger<RegisterOrchestratorCommandHandler> logger
            )
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _otpSettings = otpSettings;
            _logger = logger;
        }
        public async Task<RequestResponse<RegisteredUserResult>> Handle(RegisterOrchestratorCommand request, CancellationToken cancellationToken)
        {
            Guid UserId;
            IssuedOtpDto issuedOtp;

            // Use the shared master transaction contract; dispose before sending email.
            await using (var transaction = await _unitOfWork.BeginTransactionAsync(
                System.Data.IsolationLevel.ReadCommitted, cancellationToken))
            {
                // 1. Create User
                var registerCommand = new RegisterCommand(
                    request.FullName,
                    request.Email,
                    request.Password
                );

                var registerResponce = await _mediator.Send(
                    registerCommand,
                    cancellationToken
                );

                if (!registerResponce.Success)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return RequestResponse<RegisteredUserResult>.Fail
                        (
                          registerResponce.StatusCode,
                          registerResponce.Errors
                        );
                }

                UserId = registerResponce.Data;

                // Step2: Send Otp
                var normalizedEmail = request.Email.Trim();
                var OtpResponse = await _mediator.Send(new SendOtpCommand(UserId, normalizedEmail) , cancellationToken);

                if (!OtpResponse.Success)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return RequestResponse<RegisteredUserResult>.Fail(
                        OtpResponse.StatusCode,
                        OtpResponse.Errors
                    );
                }
                await transaction.CommitAsync(cancellationToken);
                issuedOtp = OtpResponse.Data!;
            }

            // SMTP is deliberately outside the database transaction.

            var emailSent = true;

            try
            {
                var subject = "Verify Your Email";

                var body = $"""
                    Hello {issuedOtp.FullName},
                    
                    Your verification code is: {issuedOtp.Otp}
                    
                    This code expires in {_otpSettings.Value.ExpirationMinutes} minutes.
                    
                    If you did not request this code, please ignore this email.
                    """;

                await _emailService.SendEmailAsync(
                    issuedOtp.Email,
                    subject,
                    body,
                    cancellationToken
                );
            }
            catch (EmailSendingException ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to send OTP email to {Email}.",
                    issuedOtp.Email
                );
                emailSent = false;
            }
            // 5. Return final response
            var result = new RegisteredUserResult(
                UserId,
                issuedOtp.Email,
                emailSent
            );

            return RequestResponse<RegisteredUserResult>.OK(result, 201);
        }
    }
}
