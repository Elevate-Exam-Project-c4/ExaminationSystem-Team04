using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminManageOptions.DTOs;
using exam_system.Features.Quizzes.AdminManageOptions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageOptions.Handlers
{
    public class GetOptionByIdQueryHandler : IRequestHandler<GetOptionByIdQuery, RequestResponse<GetByIdOptionDTO>>
    {
        private readonly IGenericRepository<Option, Guid> genericRepository;

        public GetOptionByIdQueryHandler(IGenericRepository<Option, Guid> genericRepository )
        {
            this.genericRepository = genericRepository;
        }
        public async Task<RequestResponse<GetByIdOptionDTO>> Handle(GetOptionByIdQuery request, CancellationToken cancellationToken)
        {
            var optionDTO = await genericRepository.GetAll().AsNoTracking().Where(o => o.Id == request.id && !o.IsDeleted).Select(o => new GetByIdOptionDTO()
            {
                Id = o.Id,
                Text = o.Text,
                DeletedAt = o.DeletedAt,
                IsDeleted = o.IsDeleted,
                CreatedAt = o.CreatedAt,
                UpdatedAt = o.UpdatedAt

            }).FirstOrDefaultAsync(cancellationToken);
            if(optionDTO == null)
            {
                IDictionary<string, string[]> errors = new Dictionary<string, string[]>()
                {
                    { "Option" , new string []{"option not found"} }
                };
                return RequestResponse<GetByIdOptionDTO>.Fail(404, errors);
            }
            
            
            return RequestResponse<GetByIdOptionDTO>.OK(optionDTO, 200);


        }
    }
}