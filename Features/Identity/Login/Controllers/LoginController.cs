using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.Login.DTOs;
using exam_system.Features.Identity.Login.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Features.Identity.Login.Controllers
{

    [Route("api/auth")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LoginController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model, CancellationToken cancellationToken)
        {
            var command = new LoginCommand
            {
                Email = model.Email,
                Password = model.Password
            };

            var response = await _mediator.Send(command, cancellationToken);

            if (!response.Success)
            {
                var errorResponse = EndpointResponse<LoginResult>.Fail(
                    response.StatusCode,
                    "Login failed.",
                    response.Errors
                );

                return StatusCode(response.StatusCode, errorResponse);
            }
            var loginResult = response.Data!;

            SetRefreshTokenCookie(loginResult);

            var loginResponse = new LoginResponseDto
            {
                Token = loginResult.AccessToken,
                Name = loginResult.Name,
                Role = loginResult.Role
            };

            var successResponse = EndpointResponse<LoginResponseDto>.OK(
                loginResponse,
                response.StatusCode,
                "Login successful."
            );

            return StatusCode(successResponse.StatusCode, successResponse);
        }


        private void SetRefreshTokenCookie(LoginResult loginResult)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = loginResult.RefreshTokenExpiresAt,
                Path = "/api/auth"
            };

            Response.Cookies.Append(
                "refreshToken",
                loginResult.RefreshToken,
                cookieOptions);
        }
    }
}
