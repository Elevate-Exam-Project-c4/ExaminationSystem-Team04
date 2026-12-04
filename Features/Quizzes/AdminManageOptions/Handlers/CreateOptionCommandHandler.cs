using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageOptions.Handlers
{
    public class CreateOptionCommandHandler : IRequestHandler<CreateOptionCommand, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<Option, Guid> genericRepository;
        private readonly IUnitOfWork unitOfWork;

        public CreateOptionCommandHandler(IGenericRepository<Option, Guid> genericRepository , IUnitOfWork unitOfWork )
        {
            this.genericRepository = genericRepository;
            this.unitOfWork = unitOfWork;
        }
        public  async Task<RequestResponse<Guid>> Handle(CreateOptionCommand request, CancellationToken cancellationToken)
        {
            var option = new Option()
            {
                Text = request.text,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            genericRepository.Add(option);
            
            var res =  await unitOfWork.SaveChangesAsync();
           return res > 0 ? RequestResponse<Guid>.OK(option.Id , 201)   :  RequestResponse<Guid>.Fail(400, new Dictionary<string, string[]>() { { "Error", new string[] { "Failed to create option" } } });

        }
    }
}
