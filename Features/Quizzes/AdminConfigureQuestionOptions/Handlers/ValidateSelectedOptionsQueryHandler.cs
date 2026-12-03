using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Handlers
{
    public class ValidateSelectedOptionsQueryHandler : IRequestHandler<ValidateSelectedOptionsQuery, RequestResponse<bool>>
    {
        private readonly IGenericRepository<Option, Guid> genericRepository;
        private readonly IUnitOfWork unitOfWork;

        public ValidateSelectedOptionsQueryHandler(IGenericRepository<Option,Guid> genericRepository )
        {
            this.genericRepository = genericRepository;
            
        }
        public async  Task<RequestResponse<bool>> Handle(ValidateSelectedOptionsQuery request, CancellationToken cancellationToken)
        {
            // check all options exist

            var options = await genericRepository.GetAll().AsNoTracking().
 
              Where(x => request.optionIds.Contains(x.Id))
               .Select(x => new
                 {
                   x.Id,
                 x.IsDeleted,
                 x.Text
               })
              .ToListAsync(cancellationToken);

            if (options.Count()!=request.optionIds.Distinct().Count())
            {
                var error = new Dictionary<string, string[]>
                    {
                        { "OptionIds", new[] { "One or more options do not exist." } }
                    };
               return  RequestResponse<bool>.Fail(400, error);


            }

            if(options.Any(x => x.IsDeleted))
            {

                var error = new Dictionary<string, string[]>
                    {
                        { "OptionIds", new[] { "Cannot Select Deleted Options" } }
                    };
              return   RequestResponse<bool>.Fail(400, error);

            }

            bool hasDuplicateText = options.Select(x => x.Text.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase).Count() != options.Count();

            if (hasDuplicateText)
                return RequestResponse<bool>.Fail(400,
                    new Dictionary<string, string[]>
                    {
                        { "OptionIds", new[] { "Duplicate option texts are not allowed." } }
                    });

            return RequestResponse<bool>.OK(true);

        }
    }
}
