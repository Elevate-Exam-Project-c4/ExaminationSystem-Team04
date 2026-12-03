using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries
{
    public record GetQuestionQuizLinkedQuery(Guid questionId) : IRequest<RequestResponse<List<QuestionQuizLinkDTO>>>;
    
    
}
