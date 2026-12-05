using exam_system.Features.Diplomas.EnrollDiploma.Commands;
using exam_system.Features.Diplomas.EnrollDiploma.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Diplomas.EnrollDiploma.Handlers;

public sealed class EnrollDiplomaHandler : IRequestHandler<EnrollDiplomaCommand, RequestResponse<EnrollmentResult>>
{
    private readonly IDiplomaRepository _repository;

    public EnrollDiplomaHandler(IDiplomaRepository repository)
    {
        _repository = repository;
    }

    public async Task<RequestResponse<EnrollmentResult>> Handle(EnrollDiplomaCommand request, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var result = await _repository.EnrollStudentAsync(request.DiplomaId, request.StudentId, now, ct);
        switch (result)
        {
            case DiplomaEnrollmentResult.Created:
                return RequestResponse<EnrollmentResult>.Succeed(new EnrollmentResult(request.DiplomaId, now));
            case DiplomaEnrollmentResult.DiplomaNotFound:
                return RequestResponse<EnrollmentResult>.Failure(ErrorCode.DiplomaNotFound);
            case DiplomaEnrollmentResult.AlreadyEnrolled:
                return RequestResponse<EnrollmentResult>.Failure(ErrorCode.AlreadyEnrolled);
            default:
                throw new InvalidOperationException("Unexpected enrollment result.");
        }
    }
}
