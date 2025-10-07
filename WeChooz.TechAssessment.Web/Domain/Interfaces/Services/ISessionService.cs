using WeChooz.TechAssessment.Web.Domain.Entities;

namespace WeChooz.TechAssessment.Web.Domain.Interfaces;

public interface ISessionService
{
    Task<IEnumerable<Session>> GetAllSessionsAsync();
    Task<Session?> GetSessionByIdAsync(int id);
    Task<Session> CreateSessionAsync(Session session);
    Task<bool> UpdateSessionAsync(Session session);
    Task<bool> DeleteSessionAsync(int id);
    Task<bool> EnrollParticipantAsync(int sessionId, int participantId);
    Task<bool> UnenrollParticipantAsync(int sessionId, int participantId);
    Task<bool> IsSessionFullAsync(int sessionId);
    Task<int> GetAvailableSpotsAsync(int sessionId);
    Task<IEnumerable<Session>> GetUpcomingSessionsAsync();
    Task<IEnumerable<Session>> GetSessionsByDateRangeAsync(DateTime startDate, DateTime endDate);
}
