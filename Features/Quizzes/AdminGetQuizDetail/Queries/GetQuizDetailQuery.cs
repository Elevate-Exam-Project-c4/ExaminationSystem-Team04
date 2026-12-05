using exam_system.Features.Shared;
using exam_system.Features.Shared.QuizSettingsRequest;
using MediatR;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Queries
{
    public record GetQuizDetailQuery(Guid DiplomaId, Guid QuizId) : IRequest<QuizResult<QuizResponse>>;    
    
}
