using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageOptions.Handlers
{
    public class DeleteOptionCommandHandler : IRequestHandler<DeleteOptionCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<Option, Guid> genericRepository;
        private readonly IUnitOfWork unitOfWork;

        public DeleteOptionCommandHandler(IGenericRepository<Option, Guid> genericRepository , IUnitOfWork unitOfWork )
        {
            this.genericRepository = genericRepository;
            this.unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<bool>> Handle(DeleteOptionCommand request, CancellationToken cancellationToken)
        {


            var option = await genericRepository.GetAll().Where(x => x.Id == request.id && !x.IsDeleted).FirstOrDefaultAsync();
            if(option == null)
            {
                var errors = new Dictionary<string, string[]>
                {
                    { "Option"  , new string []{"Option Not Found"}
                }};
                return RequestResponse<bool>.Fail(404, errors);
            }
            // Cannot Delete Option Linked To Active Question.

            var isLinked = await genericRepository.GetAll().Where(x => x.Id == request.id).SelectMany(x => x.QuestionOptions)
                .AnyAsync(x => x.OptionId == request.id && !x.IsDeleted && !x.Question.IsDeleted);

            if(isLinked)
            {
                var errors = new Dictionary<string, string[]>
                {
                    { "Option"  , new string []{"Cannot Delete Option Linked To Active Question"}
                }};
                return RequestResponse<bool>.Fail(409, errors);
            }

            genericRepository.SoftDelete(option);
            var res = await unitOfWork.SaveChangesAsync();
            return res > 0 ? RequestResponse<bool>.OK(true, 200) : RequestResponse<bool>.Fail(400, new Dictionary<string, string[]>
                {
                    { "Option"  , new string []{"Failed To Delete The Option "}
                }});



        }
    }
}
