using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.Queries;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.Handlers;

public sealed class GetActiveDiplomaQueryHandler : IRequestHandler<GetActiveDiplomaQuery, bool>
{
    private readonly IGenericRepository<Diploma, Guid> _diplomaRepository;

    public GetActiveDiplomaQueryHandler(IGenericRepository<Diploma, Guid> diplomaRepository)
    {
        _diplomaRepository = diplomaRepository;
    }

    public Task<bool> Handle(GetActiveDiplomaQuery query, CancellationToken cancellationToken) =>
        _diplomaRepository.GetAll()
            .AnyAsync(diploma => diploma.Id == query.DiplomaId && !diploma.IsDeleted, cancellationToken);
}
