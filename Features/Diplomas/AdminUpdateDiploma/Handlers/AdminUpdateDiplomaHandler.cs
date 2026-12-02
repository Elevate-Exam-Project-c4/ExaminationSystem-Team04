using exam_system.Features.Diplomas.DTOs;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas;

public sealed class AdminUpdateDiplomaHandler : IRequestHandler<UpdateDiplomaCommand, RequestResponse<DiplomaDto>>
{
    private readonly IDiplomaRepository _repository;
    private readonly IValidator<DiplomaRequestDto> _validator;
    public AdminUpdateDiplomaHandler(IDiplomaRepository repository, IValidator<DiplomaRequestDto> validator)
    {
        _repository = repository;
        _validator = validator;
    }

    public async Task<RequestResponse<DiplomaDto>> Handle(UpdateDiplomaCommand request, CancellationToken ct)
    {
        if (request.Id == Guid.Empty) return RequestResponse<DiplomaDto>.Failure(ErrorCode.DiplomaNotFound);
        if (request.Data is null)
            return RequestResponse<DiplomaDto>.Failure(ErrorCode.ValidationError,
                new Dictionary<string, string[]> { ["Data"] = ["Diploma data is required."] });
        var validation = await _validator.ValidateAsync(request.Data, ct);
        if (!validation.IsValid) return DiplomaResponses.Invalid<DiplomaDto>(validation);

        // Atomic filtered update: never overwrites a diploma that has been soft deleted.
        var diploma = new Diploma
        {
            Id = request.Id, Title = request.Data.Title!,
            Description = request.Data.Description, UpdatedAt = DateTime.UtcNow
        };
        var affected = await _repository.UpdateDetailsAsync(diploma, ct);
        if (affected == 0) return RequestResponse<DiplomaDto>.Failure(ErrorCode.DiplomaNotFound);
        return RequestResponse<DiplomaDto>.Succeed(new DiplomaDto
        {
            Id = request.Id, Title = request.Data.Title!, Description = request.Data.Description
        });
    }
}
