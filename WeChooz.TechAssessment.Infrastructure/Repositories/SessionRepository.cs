using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.IRepositories;
using WeChooz.TechAssessment.Infrastructure.Persistance;

namespace WeChooz.TechAssessment.Infrastructure.Repositories;

public class SessionRepository(ApplicationDbContext context) : BaseRepository<Session>(context), ISessionRepository
{
    public async Task<IEnumerable<Session>> GetByCourseIdAsync(Guid courseId) =>
        await _context.Sessions
            .Include(s => s.Course)
            .Where(s => s.CourseId == courseId)
            .ToListAsync();

    public async Task<int> GetMaximumPlacesAsync(Guid sessionId)
    {
        var session = await _context.Sessions
            .Include(s => s.Course)
            .FirstOrDefaultAsync(s => s.Id == sessionId);
        return session?.Course?.MaxCapacity ?? 0;
    }

    public async Task<int> GetParticipantCountAsync(Guid sessionId) =>
        await _context.SessionParticipants.CountAsync(sp => sp.SessionId == sessionId);

    public async Task<(IEnumerable<Session> Sessions, int TotalCount)> SearchSessionsAsync(
        string? searchQuery,
        string? targetAudience,
        string? deliveryMode,
        string? dateFilter,
        DateTime? dateValue,
        DateTime? startDate,
        DateTime? endDate,
        int page,
        int pageSize)
    {
        var query = _context.Sessions
            .Include(s => s.Course)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            var searchTerm = searchQuery.ToLower();
            query = query.Where(s =>
                s.Course.Name.ToLower().Contains(searchTerm) ||
                s.Course.ShortDescription.ToLower().Contains(searchTerm) ||
                s.Course.LongDescriptionMarkdown.ToLower().Contains(searchTerm) ||
                (s.Course.TrainerFirstName + " " + s.Course.TrainerLastName).ToLower().Contains(searchTerm));
        }

        if (!string.IsNullOrWhiteSpace(targetAudience))
        {
            query = query.Where(s => s.Course.TargetAudience.ToLower().Contains(targetAudience.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(deliveryMode))
        {
            query = query.Where(s => s.DeliveryMode.ToLower() == deliveryMode.ToLower());
        }

        if (!string.IsNullOrWhiteSpace(dateFilter) && dateValue.HasValue)
        {
            switch (dateFilter.ToLower())
            {
                case "before":
                    query = query.Where(s => s.StartDate < dateValue.Value);
                    break;
                case "after":
                    query = query.Where(s => s.StartDate > dateValue.Value);
                    break;
            }
        }

        if (dateFilter?.ToLower() == "between" && startDate.HasValue && endDate.HasValue)
        {
            query = query.Where(s => s.StartDate >= startDate.Value && s.StartDate <= endDate.Value);
        }

        query = query.OrderBy(s => s.StartDate);

        var totalCount = await query.CountAsync();

        var sessions = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (sessions, totalCount);
    }
}