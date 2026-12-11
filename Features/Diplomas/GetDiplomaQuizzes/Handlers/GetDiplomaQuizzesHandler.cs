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
        var data = await _repository.GetPublishedQuizzesAsync(request.Id, request.StudentId, request.Now, ct);
        var activeQuizId = await _repository.GetStudentActiveQuizAsync(request.StudentId, request.Now, ct);
        foreach (var quiz in data)
        {
            quiz.RemainingAttempts = quiz.MaxAttempts.HasValue ? Math.Max(0, quiz.MaxAttempts.Value - quiz.FinalizedAttempts) : null;
            quiz.Availability = request.Now < quiz.StartDate ? "Upcoming" :
                request.Now < quiz.EndDate ? "Available" : quiz.HasActiveAttempts ? "Entry Closed" : "Finished";
            quiz.CanResume = activeQuizId == quiz.Id;
            if (!quiz.CanResume)
            {
                quiz.StartBlockedReason = activeQuizId.HasValue ? "Another active attempt" :
                    request.Now < quiz.StartDate ? "Not open" :
                    request.Now >= quiz.EndDate ? "Closed" :
                    !quiz.IsEnrolled ? "Not enrolled" :
                    quiz.RemainingAttempts == 0 ? "Attempts exhausted" : null;
                quiz.CanStart = quiz.StartBlockedReason is null;
            }
        }
        return RequestResponse<List<StudentQuizDto>>.Succeed(data);
    }
}
