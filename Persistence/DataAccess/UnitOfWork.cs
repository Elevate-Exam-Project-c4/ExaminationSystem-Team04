using System.Data;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace exam_system.Persistence.DataAccess;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        => BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

    public Task<IDbContextTransaction> BeginTransactionAsync(
        IsolationLevel isolationLevel,
        CancellationToken cancellationToken = default)
        => _context.Database.BeginTransactionAsync(isolationLevel, cancellationToken);

    public async Task<T> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default)
        where T : RequestResponse
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken);

        var result = await operation(cancellationToken);
        if (!result.Success)
        {
            try
            {
                await transaction.RollbackAsync(cancellationToken);
            }
            finally
            {
                _context.ChangeTracker.Clear();
            }

            return result;
        }

        await transaction.CommitAsync(cancellationToken);
        return result;
    }
    public void DiscardTrackedChanges(object entity)
    {
        var entry = _context.Entry(entity);

        if (entry.State == EntityState.Added)
        {
            entry.State = EntityState.Detached;
        }
        else if (entry.State == EntityState.Modified ||
                 entry.State == EntityState.Deleted)
        {
            entry.CurrentValues.SetValues(entry.OriginalValues);

            entry.State = EntityState.Unchanged;
        }
    } 
    }
