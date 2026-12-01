using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace exam_system.Features.Diplomas;
public sealed record UpdateDiplomaCommand(Guid Id, DiplomaRequestDto Data) : IRequest<EndpointResponse<DiplomaDto>>;
