using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using MediatR;

namespace exam_system.Features.Shared
{
    public static class GetQuizDetailEndpoint
    {
        public static void Map(RouteGroupBuilder group) => group.MapGet("/{quizId:guid}", Handle);

        private static async Task<IResult> Handle(
            Guid diplomaId, Guid quizId, ISender sender, CancellationToken ct)
        {
            var result = await sender.Send(new GetQuizDetailQuery(diplomaId, quizId), ct);
            return result.ToHttp();
        }
    }
}
