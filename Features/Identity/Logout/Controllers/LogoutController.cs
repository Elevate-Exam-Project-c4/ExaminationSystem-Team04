using exam_system.Features.Identity.Logout.Commands;
using exam_system.Features.Identity.Logout.ViewModel;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Features.Identity.Logout.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class LogoutController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LogoutController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("logout")]
        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken)
        {
            if (Request.Cookies.TryGetValue("refreshToken", out var refreshToken)
                && !string.IsNullOrWhiteSpace(refreshToken))
            {
                await _mediator.Send(new LogoutCommand(refreshToken),cancellationToken);
            }

            Response.Cookies.Delete(
                "refreshToken",
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    Path = "/api/auth"
                });

            var viewModel = new LogoutViewModel
            {
                LoggedOut = true
            };

            var response = EndpointResponse<LogoutViewModel>.OK(
                viewModel,
                200,
                "Logged out successfully."
            );

            return Ok(response);
        }
    }
}
