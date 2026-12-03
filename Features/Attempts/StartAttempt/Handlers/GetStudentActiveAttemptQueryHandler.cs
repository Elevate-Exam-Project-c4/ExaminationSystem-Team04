using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers
{
    public class GetStudentActiveAttemptQueryHandler : IRequestHandler<GetStudentActiveAttemptQuery, RequestResponse<StudentActiveAttemptDTO ?>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> genericRepository;

        public GetStudentActiveAttemptQueryHandler(IGenericRepository<QuizAttempt , Guid> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public async  Task<RequestResponse<StudentActiveAttemptDTO?>> Handle(GetStudentActiveAttemptQuery request, CancellationToken cancellationToken)
        {

            // get first active attempt for that student or null if not exists
            var studentApptempt = await genericRepository.GetAll()
                .Where(x => request.studentId == x.StudentId && x.Status == Common.Enums.QuizAttemptStatus.InProgress
                && !x.IsDeleted).Select( x => new StudentActiveAttemptDTO
                {
                    AttemptId = x.Id,
                    QuizId = x.QuizId,
                    AttemptDeadline = x.AttemptDeadline,
                }

                ).FirstOrDefaultAsync(cancellationToken);

            return RequestResponse<StudentActiveAttemptDTO?>.OK(studentApptempt, 200);
        }
    }
}
