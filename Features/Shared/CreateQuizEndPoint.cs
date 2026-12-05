using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Shared.QuizSettingsRequest;
using MediatR;
using exam_system.Features.Shared;
using exam_system.Domain.Entities.Quizzes;
namespace exam_system.Features.Quizzes
{
    public class CreateQuizEndPoint
    {
        public static class CreateQuizEndpoint
        {
            public static void Map(RouteGroupBuilder group) =>
                group.MapPost("/", Handle);

            private static async Task<IResult> Handle(
                Guid diplomaId,
                QuizSettingsRequest result,
                ISender sender,
                CancellationToken cancel)
            {
                var sending = await sender.Send(
                    new CreateQuizCommand(
                        diplomaId,
                        result.Title,
                        result.Instructions,
                        result.StartDate,
                        result.EndDate,
                        result.DurationMinutes,
                        result.PassScore,
                        result.MaxAttempts),
                    cancel);

                return result.ToHttp(sending, q => $"/api/admin/diplomas/{diplomaId}/quizzes/{q.Id}");
            }
        }
    }
}
