using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.IRepositories;
using WeChooz.TechAssessment.Infrastructure.Persistance;

namespace WeChooz.TechAssessment.Infrastructure.Repositories;

public class ParticipantRepository(ApplicationDbContext context) : BaseRepository<Participant>(context), IParticipantRepository
{
    public async Task<IEnumerable<Participant>> GetBySessionIdAsync(Guid sessionId) =>
        await _context.Participants
            .Include(p => p.SessionParticipants)
            .ThenInclude(sp => sp.Session)
            .Where(p => p.SessionParticipants.Any(sp => sp.SessionId == sessionId))
            .ToListAsync();
    public async Task<(IEnumerable<Participant> Items, int TotalCount)> GetPaginatedAsync(
        int page,
        int pageSize,
        string? search = null,
        string? sortBy = null,
        string? sortDirection = "asc",
        string? companyFilter = null)
    {
        var query = _context.Participants.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                p.FirstName.Contains(search) ||
                p.LastName.Contains(search) ||
                p.Email.Contains(search) ||
                p.CompanyName.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(companyFilter))
            query = query.Where(p => p.CompanyName == companyFilter);

        var totalCount = await query.CountAsync();

        var isDescending = sortDirection?.ToLower() == "desc";
        query = (!string.IsNullOrWhiteSpace(sortBy) ? sortBy.ToLower() : "lastname") switch
        {
            "firstname" => isDescending ? query.OrderByDescending(p => p.FirstName) : query.OrderBy(p => p.FirstName),
            "lastname" => isDescending ? query.OrderByDescending(p => p.LastName) : query.OrderBy(p => p.LastName),
            "email" => isDescending ? query.OrderByDescending(p => p.Email) : query.OrderBy(p => p.Email),
            "companyname" => isDescending ? query.OrderByDescending(p => p.CompanyName) : query.OrderBy(p => p.CompanyName),
            _ => query.OrderBy(p => p.LastName)
        };

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}