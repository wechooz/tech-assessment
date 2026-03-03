using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Domain.Entities;

namespace WeChooz.TechAssessment.Application.Interfaces;

public interface IParticipantService
{
    Task<IReadOnlyList<Participant>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken = default);
    Task<Participant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Participant> CreateAsync(Guid sessionId, CreateParticipantInput input, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
