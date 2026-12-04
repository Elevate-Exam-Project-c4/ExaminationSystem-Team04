using Microsoft.EntityFrameworkCore.Storage;

namespace exam_system.Persistence.DataAccess;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
    //atomicity of operations
    Task<IDbContextTransaction> BeginTransactionAsync();

}
