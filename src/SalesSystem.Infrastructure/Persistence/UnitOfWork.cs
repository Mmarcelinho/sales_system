using SalesSystem.Domain.Common.Interfaces;

namespace SalesSystem.Infrastructure.Persistence;

public sealed class UnitOfWork(DbSession session) : IUnitOfWork
{
    private readonly DbSession _session = session;

    public Task BeginAsync()
    {
        _session.Transaction = _session.Connection.BeginTransaction();
        return Task.CompletedTask;
    }

    public Task CommitAsync()
    {
        _session.Transaction?.Commit();
        _session.Transaction?.Dispose();
        _session.Transaction = null;
        return Task.CompletedTask;
    }

    public Task RollbackAsync()
    {
        _session.Transaction?.Rollback();
        _session.Transaction?.Dispose();
        _session.Transaction = null;
        return Task.CompletedTask;
    }
}