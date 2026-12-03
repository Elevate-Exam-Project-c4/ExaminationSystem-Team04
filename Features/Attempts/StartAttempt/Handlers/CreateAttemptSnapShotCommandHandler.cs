
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Handlers
{
    public class CreateAttemptSnapShotCommandHandler
        : IRequestHandler<CreateAttemptSnapShotCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<AttemptQuestion, Guid> genericRepository;
        private readonly IUnitOfWork unitOfWork;

        public CreateAttemptSnapShotCommandHandler(
            IGenericRepository<AttemptQuestion, Guid> genericRepository,
            IUnitOfWork unitOfWork)
        {
            this.genericRepository = genericRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse<bool>> Handle(
            CreateAttemptSnapShotCommand request,
            CancellationToken cancellationToken)
        {
            
            if (request.Questions == null || !request.Questions.Any())
            {
                var error = new Dictionary<string, string[]>
                {
                    { "Question", new[] { "No Questions Provided" } }
                };

                return RequestResponse<bool>.Fail(400, error);
            }

            var shuffledQuestions = request.Questions
                .OrderBy(_ => Guid.NewGuid())
                .ToList();

            for (int i = 0; i < shuffledQuestions.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var question = shuffledQuestions[i];

                // Validate options
                if (question.Options == null)
                {
                    var error = new Dictionary<string, string[]>
                    {
                        { "Options", new[] { "Question options cannot be null." } }
                    };

                    return RequestResponse<bool>.Fail(400, error);
                }

                
                var questionAttempt = new AttemptQuestion
                {
                    Id = Guid.NewGuid(),
                    AttemptId = request.AttemptId,
                    OriginalQuestionId = question.QuestionId,
                    QuestionText = question.QuestionText,
                    Explanation = question.Explaination,
                    OrderIndex = i,
                    Options = new List<AttemptQuestionOptions>()
                };

                
                var shuffledOptions = question.Options
                    .OrderBy(_ => Guid.NewGuid())
                    .ToList();

                for (int j = 0; j < shuffledOptions.Count; j++)
                {
                    var option = shuffledOptions[j];

                    questionAttempt.Options.Add(new AttemptQuestionOptions
                    {
                        Id = Guid.NewGuid(),

                        AttemptQuestionId = questionAttempt.Id,

                        OriginalOptionId = option.OptionId,
                        OptionText = option.OptionText,
                        IsCorrect = option.IsCorrect,
                        OptionOrder = j
                    });
                }

                genericRepository.Add(questionAttempt);
            }

            var result = await unitOfWork.SaveChangesAsync();

            var errorInSaving = new Dictionary<string, string[]>
                    {
                        { "Attempt SnapShot", new[] { "Failed to create attempt snapshot." } }
                    };
            return result > 0
                ? RequestResponse<bool>.OK(true, 201)
                : RequestResponse<bool>.Fail(
                    400,
                   errorInSaving);
        }
    }
}
