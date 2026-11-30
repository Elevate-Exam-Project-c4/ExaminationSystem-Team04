using exam_system.Features.Identity.Register.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Identity.Register.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegisterController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RegisterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterOrchestratorCommand command, CancellationToken cancellationToken)
        {
            var responce = await _mediator.Send(command,  cancellationToken);

            return StatusCode(responce.StatusCode , responce);
        }


    }
}
