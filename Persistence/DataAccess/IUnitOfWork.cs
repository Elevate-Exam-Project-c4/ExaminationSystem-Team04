using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace exam_system.Persistence.DataAccess;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
    Task<IDbContextTransaction> BeginTransactionAsync(IsolationLevel isolationLevel, CancellationToken cancellationToken = default);
  
}
