using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Domain.Entities;

namespace WeChooz.TechAssessment.Application.Interfaces;

public interface ISessionService
{
    Task<IReadOnlyList<Session>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Session?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Session> CreateAsync(CreateSessionInput input, CancellationToken cancellationToken = default);
    Task<Session?> UpdateAsync(Guid id, UpdateSessionInput input, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
