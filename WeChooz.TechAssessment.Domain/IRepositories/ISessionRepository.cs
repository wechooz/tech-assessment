using WeChooz.TechAssessment.Domain.Entities;
namespace WeChooz.TechAssessment.Domain.IRepositories;
public interface ISessionRepository : IBaseRepository<Session>
{
    Task<IEnumerable<Session>> GetByCourseIdAsync(Guid courseId);
    Task<int> GetMaximumPlacesAsync(Guid sessionId);
    Task<int> GetParticipantCountAsync(Guid sessionId);
    Task<(IEnumerable<Session> Sessions, int TotalCount)> SearchSessionsAsync(
        string? searchQuery,
        string? targetAudience,
        string? deliveryMode,
        string? dateFilter,
        DateTime? dateValue,
        DateTime? startDate,
        DateTime? endDate,
        int page,
        int pageSize);
}
