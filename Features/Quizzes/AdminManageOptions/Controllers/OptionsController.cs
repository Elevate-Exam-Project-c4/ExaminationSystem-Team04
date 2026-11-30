using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using exam_system.Features.Quizzes.AdminManageOptions.Queries;
using exam_system.Features.Quizzes.AdminManageOptions.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminManageOptions.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Admin")]
    public class OptionsController : ControllerBase
    {
        private readonly IMediator mediator;

        public OptionsController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        //create option

        [HttpPost]

        public async Task<IActionResult> CreateOption([FromBody]ToCreateOptionViewModel createOptionViewModel)
        {
            var res = await mediator.Send(new CreateOptionCommand(createOptionViewModel.Text));
            if (!res.Success)
            {
                return StatusCode(res.StatusCode, EndpointResponse.Fail(res.StatusCode, "Failed To Create Option", res.Errors));
            }

            return StatusCode(res.StatusCode, EndpointResponse<Guid>.OK(res.Data, res.StatusCode, "Command Created Successully"));

        }

        // get all options

        [HttpGet]
        public async Task<IActionResult> GetOptions([FromQuery] ToGetOptionsViewModel toGetOptionsViewModel)
        {
            var res = await mediator.Send(new GetOptionsQuery(toGetOptionsViewModel.SearchTerm ,toGetOptionsViewModel.PageIndex,toGetOptionsViewModel.PageSize ));
            if (!res.Success || res.Data is null)
            {
                return StatusCode(res.StatusCode, EndpointResponse.Fail(res.StatusCode, "Failed To Load The Options", res.Errors));
            }

            var OptionsViewModel = new GetOptionsViewModel()
            {
                Options = res.Data.Items.Select(x => new GetOptionByIdViewModel
                {
                    Id = x.Id,
                    Text = x.Text,
                    IsDeleted = x.IsDeleted,
                    DeletedAt = x.DeletedAt,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,
                }).ToList(),
                PageIndex = res.Data.PageIndex,
                PageSize = res.Data.PageSize,
                TotalCount = res.Data.TotalCount,
                TotalPages = res.Data.TotalPages


            };

            return StatusCode(res.StatusCode, EndpointResponse<GetOptionsViewModel>.OK(OptionsViewModel, res.StatusCode, "Options Returned Successfully"));
        }
        // get option by id 
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetOptionById(Guid id)
        {
            var res = await mediator.Send(new GetOptionByIdQuery(id));
            if (!res.Success || res.Data is null)
            {
                return StatusCode(res.StatusCode, EndpointResponse.Fail(res.StatusCode, "Failed To Get Option With That Id ", res.Errors));
            }

            var vm = new GetOptionByIdViewModel()
            {
                Id = id,
                Text = res.Data.Text,
                DeletedAt = res.Data.DeletedAt,
                IsDeleted = res.Data.IsDeleted,
                UpdatedAt = res.Data.UpdatedAt,
                CreatedAt = res.Data.CreatedAt,
            };
            return StatusCode(res.StatusCode, EndpointResponse<GetOptionByIdViewModel>.OK(vm, res.StatusCode, "Option Loaded Successfully"));

        }
        // update option
        [HttpPut("{id:guid}")]

        public async Task<IActionResult> UpdateOption(Guid id, [FromBody]ToUpdateOptionViewModel updateOptionViewModel)
        {
            var res = await mediator.Send(new UpdateOptionCommand(id, updateOptionViewModel.Text));

            if (!res.Success)
            {
                return StatusCode(res.StatusCode, EndpointResponse.Fail(res.StatusCode, "Failed To Update Option With That Id ", res.Errors));
            }
            return StatusCode(res.StatusCode, EndpointResponse<bool>.OK(true, res.StatusCode, "Option Updated Successfully"));

        }

        // delete option 
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteOption(Guid id)
        {
            var res = await mediator.Send(new DeleteOptionCommand(id));
            if (!res.Success)
            {
                return StatusCode(res.StatusCode, EndpointResponse.Fail(res.StatusCode, "Failed To Delete Option With That Id ", res.Errors));
            }
            return StatusCode(res.StatusCode, EndpointResponse<bool>.OK(true, res.StatusCode, "Option Deleted Successfully"));


        }



    }

}
