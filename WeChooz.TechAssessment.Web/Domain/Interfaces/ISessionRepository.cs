using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Domain.Interfaces
{
    public interface ISessionRepository : IRepository<Session>
    {
        Task<IEnumerable<Session>> GetByModeAsync(SessionMode mode);
        Task<IEnumerable<Session>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<Session>> GetUpcomingSessionsAsync();
        Task<Session?> GetWithParticipantsAsync(int sessionId);
        Task<bool> AddParticipantToSessionAsync(int sessionId, int participantId);
        Task<bool> RemoveParticipantFromSessionAsync(int sessionId, int participantId);
        Task<int> GetParticipantCountAsync(int sessionId);
    }
}
