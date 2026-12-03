using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Handlers
{
    public class ReplaceQuestionOptionsCommandHandler : IRequestHandler<ReplaceQuestionOptionsCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<QuestionOption, Guid> genericRepository;
        private readonly IUnitOfWork unitOfWork;

        public ReplaceQuestionOptionsCommandHandler(IGenericRepository<QuestionOption , Guid> genericRepository , IUnitOfWork unitOfWork )
        {
            this.genericRepository = genericRepository;
            this.unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<bool>> Handle(ReplaceQuestionOptionsCommand request, CancellationToken cancellationToken)
        {
            // get past options for that question
            var options = await genericRepository.GetAll().Where(x => x.QuestionId == request.questionId && !x.IsDeleted).ToListAsync();

            // for each past option do soft delete.
            var transaction = await unitOfWork.BeginTransactionAsync();
            try
            {
                
                foreach (var option in options)
                {
                    option.IsDeleted = true;
                    option.DeletedAt = DateTime.UtcNow;
                    genericRepository.Update(option);
                }
                // to deactive first then add 
                await unitOfWork.SaveChangesAsync();
                // create the configuration (new QuestionOption)
                foreach (var choice in request.options)
                {
                    var questionOption = new QuestionOption()
                    {

                        IsCorrect = choice.IsCorrect,
                        OptionId = choice.OptionId,
                        OrderIndex = choice.OrderIndex,
                        QuestionId = request.questionId,

                    };
                    genericRepository.Add(questionOption);

                }
                //save 
                var res = await unitOfWork.SaveChangesAsync();
                if (res <= 0)
                {
                   await transaction.RollbackAsync();
                    return RequestResponse<bool>.Fail(
                        400,
                        new Dictionary<string, string[]>
                        {
                        { "Error", new[] { "Failed to replace question options." } }
                        });
                }

                await transaction.CommitAsync();
                return RequestResponse<bool>.OK(true);

            }catch
            {

                await transaction.RollbackAsync();
                return RequestResponse<bool>.Fail(
                        400,
                        new Dictionary<string, string[]>
                        {
                        { "Error", new[] { "Failed to replace question options." } }
                        });

            }
            


           
          
            
        }
    }
}
