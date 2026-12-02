using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record GetDiplomaQuizzesQuery(Guid Id) : IRequest<RequestResponse<List<StudentQuizDto>>>;
