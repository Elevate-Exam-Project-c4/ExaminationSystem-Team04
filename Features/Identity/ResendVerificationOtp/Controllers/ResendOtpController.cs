using exam_system.Features.Identity.ResendVerificationOtp.Commands;
using exam_system.Features.Identity.ResendVerificationOtp.ViewModel;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Features.Identity.ResendVerificationOtp.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class ResendOtpController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ResendOtpController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("resend-otp")]
        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> ResendVerificationOtp([FromBody] ResendOtpViewModel model,CancellationToken cancellationToken)
        {
            var command = new ResendOtpCommand(
                model.Email?.Trim() ?? string.Empty
            );

            var response = await _mediator.Send(command, cancellationToken);

            if (!response.Success)
            {
                // Add Retry-After header when the resend limit is exceeded.
                if (response.StatusCode == StatusCodes.Status429TooManyRequests &&
                    response.Errors.TryGetValue("RetryAfterSeconds", out var retryValues) &&
                    int.TryParse(retryValues.FirstOrDefault(), out var retryAfterSeconds))
                {
                    Response.Headers.RetryAfter = retryAfterSeconds.ToString();
                }

                var errorResponse = EndpointResponse<bool>.Fail(
                    response.StatusCode,
                    "Resending verification OTP failed.",
                    response.Errors
                );

                return StatusCode(errorResponse.StatusCode, errorResponse);
            }

            var successResponse = EndpointResponse<bool>.OK(
                response.Data,
                response.StatusCode,
                "If an eligible account exists, a verification code will be sent to the supplied email address."
            );

            return StatusCode(successResponse.StatusCode, successResponse);
        }
    }
}
