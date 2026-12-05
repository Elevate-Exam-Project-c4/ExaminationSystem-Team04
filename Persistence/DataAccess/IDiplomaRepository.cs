using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;

namespace exam_system.Persistence.DataAccess;

public enum DiplomaEnrollmentResult { Created, DiplomaNotFound, AlreadyEnrolled }

public interface IDiplomaRepository : IGenericRepository<Diploma, Guid>
{
    Task<DiplomaEnrollmentResult> EnrollStudentAsync(Guid diplomaId, Guid studentId, DateTime enrolledAt, CancellationToken ct);
    Task<Diploma?> GetActiveForUpdateAsync(Guid id, CancellationToken ct);
    Task<bool> HasActiveEnrollmentsAsync(Guid id, CancellationToken ct);
    Task<int> UpdateDetailsAsync(Diploma diploma, CancellationToken ct);
    Task<List<DiplomaDto>> BrowseAsync(bool studentVisibleOnly, CancellationToken ct);
    Task<PaginatedResult<StudentDiplomaDto>> StudentBrowseAsync(Guid StudentID , int pageNumber, int pageSize, CancellationToken ct);
    Task<DiplomaDto?> GetAsync(Guid id, bool studentVisibleOnly, CancellationToken ct);
    Task<bool> IsVisibleToStudentsAsync(Guid id, CancellationToken ct);
    Task<List<StudentQuizDto>> GetPublishedQuizzesAsync(Guid id, CancellationToken ct);
}
