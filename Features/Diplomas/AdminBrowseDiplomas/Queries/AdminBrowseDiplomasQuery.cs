using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record AdminBrowseDiplomasQuery() : IRequest<RequestResponse<List<DiplomaDto>>>;
