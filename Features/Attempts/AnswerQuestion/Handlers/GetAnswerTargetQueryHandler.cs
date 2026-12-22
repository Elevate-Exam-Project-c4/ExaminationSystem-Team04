using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.AnswerQuestion.DTOs;
using exam_system.Features.Attempts.AnswerQuestion.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AnswerQuestion.Handlers;

public class GetAnswerTargetQueryHandler(IGenericRepository<AttemptQuestion, Guid> questions)
    : IRequestHandler<GetAnswerTargetQuery, RequestResponse<AnswerTargetDto>>
{
    public async Task<RequestResponse<AnswerTargetDto>> Handle(
        GetAnswerTargetQuery request,
        CancellationToken cancellationToken)
    {

        var target = await questions.GetAll()
            .AsNoTracking()
            .Where(q => q.Id == request.QuestionId &&
                        q.AttemptId == request.AttemptId)
            .Select(q => new AnswerTargetDto
            {
                OrderIndex = q.OrderIndex,
                OptionIds = q.Options.Select(o => o.Id).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (target is null)
        {
            return RequestResponse<AnswerTargetDto>.Fail(
                400,
                new Dictionary<string, string[]>
                {
                    ["questionId"] = ["The question does not belong to this attempt."]
                });
        }

        return RequestResponse<AnswerTargetDto>.OK(target);
    }
}

