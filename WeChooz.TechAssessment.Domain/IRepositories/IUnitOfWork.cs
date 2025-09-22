namespace WeChooz.TechAssessment.Domain.IRepositories;
public interface IUnitOfWork : IDisposable
{
    ICourseRepository Courses { get; }
    ISessionRepository Sessions { get; }
    IParticipantRepository Participants { get; }
    ISessionParticipantRepository SessionParticipants { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
