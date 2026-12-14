using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record GetDiplomaQuizzesQuery(Guid Id, Guid StudentId, DateTime Now) : IRequest<RequestResponse<List<StudentQuizDto>>>;
