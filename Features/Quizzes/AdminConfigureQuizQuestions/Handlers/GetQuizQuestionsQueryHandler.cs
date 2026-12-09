using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Handlers;

public class GetQuizQuestionsQueryHandler(IQuizQuestionRepository repository)
    : IRequestHandler<GetQuizQuestionsQuery, RequestResponse<List<ConfigureQuizQuestionDto>>>
{
    public async Task<RequestResponse<List<ConfigureQuizQuestionDto>>> Handle(
        GetQuizQuestionsQuery request,
        CancellationToken cancellationToken)
    {
        var items = await repository.GetQuizQuestionMembershipAsync(
            request.QuizId,
            cancellationToken);

        return RequestResponse<List<ConfigureQuizQuestionDto>>.OK(items);
    }
}