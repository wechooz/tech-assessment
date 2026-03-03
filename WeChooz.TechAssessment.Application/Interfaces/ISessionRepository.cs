using WeChooz.TechAssessment.Domain.Entities;

namespace WeChooz.TechAssessment.Application.Interfaces;

public interface ISessionRepository
{
    Task<Session?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Session?> GetByIdWithCourseAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Session>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Session>> GetAllWithCourseAsync(CancellationToken cancellationToken = default);
    Task<Session> AddAsync(Session session, CancellationToken cancellationToken = default);
    Task UpdateAsync(Session session, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
