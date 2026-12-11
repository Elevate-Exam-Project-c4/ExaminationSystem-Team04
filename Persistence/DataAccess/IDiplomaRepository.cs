using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;

namespace exam_system.Persistence.DataAccess;

public interface IDiplomaRepository : IGenericRepository<Diploma, Guid>
{
    Task<Diploma?> GetActiveForUpdateAsync(Guid id, CancellationToken ct);
    Task<bool> HasActiveEnrollmentsAsync(Guid id, CancellationToken ct);
    Task<int> UpdateDetailsAsync(Diploma diploma, CancellationToken ct);
    Task<List<DiplomaDto>> BrowseAsync(bool studentVisibleOnly, CancellationToken ct);
    Task<PaginatedResult<StudentDiplomaDto>> StudentBrowseAsync(Guid StudentID , int pageNumber, int pageSize, CancellationToken ct);
    Task<DiplomaDto?> GetAsync(Guid id, bool studentVisibleOnly, CancellationToken ct);
    Task<bool> IsVisibleToStudentsAsync(Guid id, CancellationToken ct);
    Task<List<StudentQuizDto>> GetPublishedQuizzesAsync(Guid id, Guid studentId, DateTime now, CancellationToken ct);
    Task<List<Guid>> GetExpiredAttemptsAsync(Guid diplomaId, Guid studentId, DateTime now, CancellationToken ct);
    Task<Guid?> GetStudentActiveQuizAsync(Guid studentId, DateTime now, CancellationToken ct);
}
