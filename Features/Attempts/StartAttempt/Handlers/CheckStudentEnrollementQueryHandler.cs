using exam_system.Domain.Entities.Enrollments;
using exam_system.Features.Attempts.StartAttempt.Queries;
using EnrollmentEntity = exam_system.Domain.Entities.Enrollments.Enrollment;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers
{
    public class CheckStudentEnrollementQueryHandler : IRequestHandler<CheckStudentEnrollementQuery, RequestResponse<bool>>
    {
        private readonly IGenericRepository<EnrollmentEntity, int> genericRepository;

        public CheckStudentEnrollementQueryHandler(IGenericRepository<EnrollmentEntity, int> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public async Task<RequestResponse<bool>> Handle(CheckStudentEnrollementQuery request, CancellationToken cancellationToken)
        {
            // check that student enrolled in that dipolma to start quiz.
            var enrolled = await genericRepository.GetAll().AnyAsync(x => request.diplomaId == x.DiplomaId &&
            request.studentId == x.StudentId && !x.IsDeleted
            , cancellationToken);
            if(!enrolled)
            {
                return RequestResponse<bool>.Fail(
                    403,
                    new Dictionary<string, string[]>
                    {
                        { "Enrollment", new[] { "Student is not enrolled in this diploma." } }
                    });
            }
            return RequestResponse<bool>.OK(true, 200);

        }
    }
}
