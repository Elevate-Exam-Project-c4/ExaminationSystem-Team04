using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminManageOptions.DTOs;
using exam_system.Features.Quizzes.AdminManageOptions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace exam_system.Features.Quizzes.AdminManageOptions.Handlers
{
    public class GetOptionsQueryHandler : IRequestHandler<GetOptionsQuery, RequestResponse<PaginatedResult<GetOptionsDTO>>>
    {
        private readonly IGenericRepository<Option, Guid> genericRepository;

        public GetOptionsQueryHandler(IGenericRepository<Option, Guid> genericRepository)
        {
            this.genericRepository = genericRepository;
        }

        public async Task<RequestResponse<PaginatedResult<GetOptionsDTO>>> Handle(GetOptionsQuery request, CancellationToken cancellationToken)
        {

            var query =  genericRepository.GetAll().Where(x => !x.IsDeleted);

           
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                query = query.Where(x => x.Text.Contains(request.Search));
            }
            

            var items = await query.OrderBy(x => x.CreatedAt).Skip((request.pageIndex - 1) * request.pageSize)
                .Take(request.pageSize).Select(x => new GetOptionsDTO
                {
                    Id = x.Id,
                    Text = x.Text,
                    DeletedAt = x.DeletedAt,
                    IsDeleted = x.IsDeleted,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,
                }).ToListAsync();

            var paginatedResult = new PaginatedResult<GetOptionsDTO>
            {
                Items = items,
                PageIndex = request.pageIndex,
                PageSize = request.pageSize,
                TotalCount = await query.CountAsync(cancellationToken)
            };

            return RequestResponse<PaginatedResult<GetOptionsDTO>>.OK(paginatedResult, 200);


     } }
}
