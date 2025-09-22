using WeChooz.TechAssessment.Domain.Entities;
namespace WeChooz.TechAssessment.Domain.IRepositories;
public interface ISessionParticipantRepository : IBaseRepository<SessionParticipant>
{
    Task<SessionParticipant?> GetBySessionAndParticipantAsync(Guid sessionId, Guid participantId);
    Task<IEnumerable<SessionParticipant>> GetBySessionIdAsync(Guid sessionId);
    Task<bool> HasActiveSessionsAsync(Guid participantId);
}
