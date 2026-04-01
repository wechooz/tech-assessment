using WeChooz.TechAssessment.Core.Domain.Entities;

namespace WeChooz.TechAssessment.Core.Domain.Interfaces;

public interface ISessionRepository
{
    Task<IEnumerable<Session>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Session?> GetByIdWithParticipantsAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Session session, CancellationToken cancellationToken = default);
    Task UpdateAsync(Session session, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
