using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record AdminGetDiplomaQuery(Guid Id) : IRequest<RequestResponse<DiplomaDto>>;
