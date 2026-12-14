using exam_system.Features.Identity.Login.DTOs;
using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Identity.RefreshToken.DTOs;
using exam_system.Features.Identity.RefreshToken.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Features.Identity.RefreshToken.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class RefreshTokenController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RefreshTokenController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
        {
            if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken)
                || string.IsNullOrWhiteSpace(refreshToken))
            {
                return Unauthorized(
                    EndpointResponse<RefreshTokenViewModel>.Fail(
                        401,
                        "Refresh token is required."));
            }

            var command = new RefreshTokenCommand(refreshToken);

            var response = await _mediator.Send(command, cancellationToken);

            if (!response.Success)
            {
                var errorResponse = EndpointResponse<RefreshTokenViewModel>.Fail(
                    response.StatusCode,
                    "Token refresh failed.",
                    response.Errors
                );

                if (response.StatusCode == 401)
                {
                    Response.Cookies.Delete(
                        "refreshToken",
                        new CookieOptions
                        {
                            Path = "/api/auth",
                            Secure = Request.IsHttps,
                            SameSite = SameSiteMode.Lax
                        });
                }

                return StatusCode(errorResponse.StatusCode, errorResponse);
            }

            var result = response.Data!;

            SetRefreshTokenCookie(result);

            var responseVM = new RefreshTokenViewModel
            {
                Token = result.AccessToken
            };

            return Ok(
                EndpointResponse<RefreshTokenViewModel>.OK(
                    responseVM,
                    200,
                    "Token refreshed successfully."));
        }

        private void SetRefreshTokenCookie(RefreshTokenResult Result)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = Result.RefreshTokenExpiresAt,
                Path = "/api/auth"
            };

            Response.Cookies.Append(
                "refreshToken",
                Result.RefreshToken,
                cookieOptions);
        }
    }
}
