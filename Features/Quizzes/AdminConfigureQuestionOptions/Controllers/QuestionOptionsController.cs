using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.DTOs;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Orchestrators;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles ="Admin")]
    public class QuestionOptionsController : ControllerBase
    {
        private readonly IMediator mediator;

        public QuestionOptionsController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        // get question options
        // get api/QuestionOptions/{questionId}
        [HttpGet("{questionId:guid}")]
        public async Task<IActionResult> GetQuestionOptions(Guid questionId)
        {
            var response = await  mediator.Send(new GetQuestionOptionsQuery(questionId));
            if(!response.Success || response.Data == null)
            {
                return StatusCode(response.StatusCode, EndpointResponse.Fail(response.StatusCode, "Failed To Load Question Options.", response.Errors));
            }
            var data = new QuestionOptionsViewModel
            {
                QuestionId = response.Data.QuestionId,
                Choices = response.Data.Choices.Select(x => new QuestionOptionItemViewModel()
                {
                    IsCorrect = x.IsCorrect ,
                    OptionId = x.OptionId,
                    OrderIndex = x.OrderIdex,
                    Text = x.Text


                }).ToList()
            };
            return StatusCode(response.StatusCode, EndpointResponse<QuestionOptionsViewModel>.OK(data,response.StatusCode , "Question Options Returned Sucessfully."));

        }

        // update question options
        // put api/QuestionOptions/{questionId}
        [HttpPut("{questionId:guid}")]
        public async Task <IActionResult> ReplaceQuestiobOptions(Guid questionId  , [FromBody]ToReplaceQuestionOptionsViewModel Options)
        {
            if (Options.Options is null)
            {
                return BadRequest(EndpointResponse.Fail(400,
                    "An options list is required.",
                    new Dictionary<string, string[]>
                    {
                        ["Options"] = ["An options list is required."]
                    }));
            }

            if (Options.Options.Any(x => x is null))
            {
                return BadRequest(EndpointResponse.Fail(400,
                    "Each option entry must be provided.",
                    new Dictionary<string, string[]>
                    {
                        ["Options"] = ["Null option entries are invalid."]
                    }));
            }

            var optionsDTo = Options.Options.Select(x => new QuestionOptionConfigurationDTO()
            {
                IsCorrect = x.IsCorrect ,
               OptionId = x.OptionId ,
              OrderIndex = x.OrderIndex,
            

            }).ToList();

            var response = await mediator.Send(new ReplaceQuestionOptionsOrchestrator(questionId, optionsDTo));
            if (!response.Success)
            {
                return StatusCode(
                    response.StatusCode,
                    EndpointResponse.Fail(
                        response.StatusCode,
                        "Failed to configure question options.",
                        response.Errors));
            }
            return StatusCode(response.StatusCode, EndpointResponse<bool>.OK(response.Data,response.StatusCode ,"Question options configured successfully."));
        }
    }
}
