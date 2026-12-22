using MediatR;

namespace exam_system.Features.Diplomas.Queries;

public sealed record GetActiveDiplomaQuery(Guid DiplomaId) : IRequest<bool>;
