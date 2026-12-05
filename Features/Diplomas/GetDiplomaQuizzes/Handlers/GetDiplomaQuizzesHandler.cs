using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed class GetDiplomaQuizzesHandler : IRequestHandler<GetDiplomaQuizzesQuery, RequestResponse<List<StudentQuizDto>>>
{
    private readonly IDiplomaRepository _repository;
    public GetDiplomaQuizzesHandler(IDiplomaRepository repository)
    {
        _repository = repository;
    }

    public async Task<RequestResponse<List<StudentQuizDto>>> Handle(GetDiplomaQuizzesQuery request, CancellationToken ct)
    {
        if (request.Id == Guid.Empty) return RequestResponse<List<StudentQuizDto>>.Failure(ErrorCode.DiplomaNotFound);
        if (!await _repository.IsVisibleToStudentsAsync(request.Id, ct))
            return RequestResponse<List<StudentQuizDto>>.Failure(ErrorCode.DiplomaNotFound);
        var data = await _repository.GetPublishedQuizzesAsync(request.Id, ct);
        return RequestResponse<List<StudentQuizDto>>.Succeed(data);
    }
}
