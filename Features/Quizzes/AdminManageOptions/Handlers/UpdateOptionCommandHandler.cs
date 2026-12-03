using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageOptions.Handlers
{
    public class UpdateOptionCommandHandler : IRequestHandler<UpdateOptionCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<Option, Guid> genericRepository;
        private readonly IUnitOfWork unitOfWork;

        public UpdateOptionCommandHandler(IGenericRepository<Option,Guid> genericRepository , IUnitOfWork unitOfWork)
        {
            this.genericRepository = genericRepository;
            this.unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<bool>> Handle(UpdateOptionCommand request, CancellationToken cancellationToken)
        {
            var option = await genericRepository.GetAll().Where(x => x.Id == request.id && !x.IsDeleted).FirstOrDefaultAsync();
            if (option == null)
            {
                var errors = new Dictionary<string, string[]>
                {
                    { "Option"  , new string []{"Option Not Found"}
                }};

                return RequestResponse<bool>.Fail(404, errors);
            }
            // cannot edit option that is linked to active question.
            // 1- there is question option by this option id 
            // 2- the relationship doesnot deleted
            // 3- the question is active(not deleted).
            bool isOptionLinkedToActiveQuestion =await genericRepository.GetAll().Where(x => x.Id == request.id).SelectMany(x => x.QuestionOptions)
                .AnyAsync(qo => qo.OptionId == request.id && !qo.IsDeleted && !qo.Question.IsDeleted);
            if(isOptionLinkedToActiveQuestion)
            {

                var errors = new Dictionary<string, string[]>
                {
                    { "Option"  , new string []{"Cannot Edit Option Linked with Active Question "}
                }};

                return RequestResponse<bool>.Fail(409, errors);
            }

            option.Text = request.newText;
            genericRepository.Update(option);
            option.UpdatedAt = DateTime.UtcNow;
            var res = await  unitOfWork.SaveChangesAsync();
            return res > 0 ? RequestResponse<bool>.OK(true, 200) : RequestResponse<bool>.Fail(400, new Dictionary<string, string[]>
                {
                    { "Option"  , new string []{"Failed To Update The Option "}
                }});
        }
    }
}
