using WeChooz.TechAssessment.Domain.Entities;
namespace WeChooz.TechAssessment.Domain.IRepositories;
public interface IParticipantRepository : IBaseRepository<Participant>
{
    Task<IEnumerable<Participant>> GetBySessionIdAsync(Guid sessionId);
    Task<(IEnumerable<Participant> Items, int TotalCount)> GetPaginatedAsync(
        int page,
        int pageSize,
        string? search = null,
        string? sortBy = null,
        string? sortDirection = "asc",
        string? companyFilter = null);
}
