using Microsoft.EntityFrameworkCore.Storage;
using WeChooz.TechAssessment.Domain.IRepositories;
using WeChooz.TechAssessment.Infrastructure.Persistance;

namespace WeChooz.TechAssessment.Infrastructure.Repositories;

public class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
{
    private IDbContextTransaction? _transaction;

    public ICourseRepository Courses { get; } = new CourseRepository(context);
    public ISessionRepository Sessions { get; } = new SessionRepository(context);
    public IParticipantRepository Participants { get; } = new ParticipantRepository(context);
    public ISessionParticipantRepository SessionParticipants { get; } = new SessionParticipantRepository(context);

    public async Task<int> SaveChangesAsync() => await context.SaveChangesAsync();

    public async Task BeginTransactionAsync() =>
        _transaction = await context.Database.BeginTransactionAsync();

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        context.Dispose();
    }
}