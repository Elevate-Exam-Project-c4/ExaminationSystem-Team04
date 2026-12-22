using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Quizzes.AdminManageQuestions.Common;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class QuestionController : ControllerBase
    {
        private readonly IMediator _mediator;
        public QuestionController(IMediator mediator)
        {
            _mediator = mediator;
        }
        //Post: api/Question
        [HttpPost]
        public async Task<IActionResult> CreateQuestion([FromBody] CreateQuestionCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);

        }
        //Get: api/Question        
        [HttpGet]
        public async Task<IActionResult> GetQuestions(
            [FromQuery] GetQuestionsQuery query)
        {
            var result = await _mediator.Send(query);

            return StatusCode(result.StatusCode, result);

        }
    
        // GET: api/Question/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetQuestionById([FromRoute] Guid id)
        {
            var query = new GetQuestionByIdQuery(id);

            var result = await _mediator.Send(query);

            return StatusCode(result.StatusCode, result);
        }
        //Delet
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteQuestion([FromRoute] Guid id)
        {
            var command = new DeleteQuestionCommand(id);

            var result = await _mediator.Send(command);

            return StatusCode(result.StatusCode, result);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateQuestion(
        //get the id from the route and the request body from the request
        [FromRoute] Guid id,
            [FromBody] UpdateQuestionRequest request)
        {
            var command = new UpdateQuestionCommand(
                id,
                request.Text,
                request.Explaination
            );

            var result = await _mediator.Send(command);

            return StatusCode(result.StatusCode, result);
        }
    }
}
