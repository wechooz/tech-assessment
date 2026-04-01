using WeChooz.TechAssessment.Core.Domain.Entities;

namespace WeChooz.TechAssessment.Core.Domain.Interfaces;

public interface IParticipantRepository
{
    Task<IEnumerable<Participant>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken = default);
    Task<Participant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Participant participant, CancellationToken cancellationToken = default);
    Task UpdateAsync(Participant participant, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
