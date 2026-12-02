using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record CreateDiplomaCommand(DiplomaRequestDto Data) : IRequest<RequestResponse<DiplomaDto>>;
