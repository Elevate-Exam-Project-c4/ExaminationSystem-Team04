using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using FluentValidation;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed class AdminCreateDiplomaHandler : IRequestHandler<CreateDiplomaCommand, RequestResponse<DiplomaDto>>
{
    private readonly IDiplomaRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<DiplomaRequestDto> _validator;
    public AdminCreateDiplomaHandler(IDiplomaRepository repository, IUnitOfWork unitOfWork, IValidator<DiplomaRequestDto> validator)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<RequestResponse<DiplomaDto>> Handle(CreateDiplomaCommand request, CancellationToken ct)
    {
        if (request.Data is null)
            return RequestResponse<DiplomaDto>.Failure(ErrorCode.ValidationError,
                new Dictionary<string, string[]> { ["Data"] = ["Diploma data is required."] });
        var validation = await _validator.ValidateAsync(request.Data, ct);
        if (!validation.IsValid) return DiplomaResponses.Invalid<DiplomaDto>(validation);
        var now = DateTime.UtcNow;
        var diploma = new Diploma { Id = Guid.NewGuid(), Title = request.Data.Title!, Description = request.Data.Description, CreatedAt = now, UpdatedAt = now };
        await _repository.AddAsync(diploma, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return RequestResponse<DiplomaDto>.Succeed(new DiplomaDto { Id = diploma.Id, Title = diploma.Title, Description = diploma.Description });
    }
}
