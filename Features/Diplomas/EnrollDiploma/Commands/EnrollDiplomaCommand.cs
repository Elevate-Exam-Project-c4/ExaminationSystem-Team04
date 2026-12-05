using exam_system.Features.Diplomas.EnrollDiploma.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.EnrollDiploma.Commands;

public sealed record EnrollDiplomaCommand(Guid DiplomaId, Guid StudentId): IRequest<RequestResponse<EnrollmentResult>>;
