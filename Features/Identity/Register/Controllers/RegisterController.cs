using Azure;
using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Identity.Register.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Features.Identity.Register.Controllers
{
    [ApiController]
    [Route("api/auth/[controller]")]
    public class RegisterController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RegisterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model, CancellationToken cancellationToken)
        {
            var command = new RegisterOrchestratorCommand(
                                model.FullName?.Trim() ?? string.Empty,
                                model.Email?.Trim() ?? string.Empty,
                                model.Password
                            );
            var response = await _mediator.Send(command,  cancellationToken);

            if (!response.Success)
            {
                var errorResponse = EndpointResponse<RegisteredUserResult>.Fail(
                    response.StatusCode,
                    "Registration failed.",
                    response.Errors
                );

                return StatusCode(errorResponse.StatusCode, errorResponse);
            }

            var successResponse = EndpointResponse<RegisteredUserResult>.OK(
                response.Data!,
                response.StatusCode,
                "Registration successful."
            );

            return StatusCode(successResponse.StatusCode, successResponse);
        }


    }
}
