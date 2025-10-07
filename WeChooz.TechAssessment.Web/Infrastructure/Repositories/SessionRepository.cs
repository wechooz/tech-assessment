using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Enums;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.Infrastructure.Data;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories;

public class SessionRepository : BaseRepository<Session>, ISessionRepository
{
    public SessionRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<IEnumerable<Session>> GetByModeAsync(SessionMode mode)
    {
        return await _dbSet
            .Include(s => s.Course)
            .Where(s => s.Mode == mode)
            .OrderBy(s => s.StartDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Session>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Include(s => s.Course)
            .Where(s => s.StartDate >= startDate && s.StartDate <= endDate)
            .OrderBy(s => s.StartDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Session>> GetUpcomingSessionsAsync()
    {
        var now = DateTime.UtcNow;
        
        return await _dbSet
            .Include(s => s.Course)
            .Include(s => s.Participants)
            .Where(s => s.StartDate > now)
            .OrderBy(s => s.StartDate)
            .ToListAsync();
    }

    public async Task<Session?> GetWithParticipantsAsync(int sessionId)
    {
        return await _dbSet
            .Include(s => s.Course)
            .Include(s => s.Participants
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName))
            .FirstOrDefaultAsync(s => s.Id == sessionId);
    }

    public async Task<bool> AddParticipantToSessionAsync(int sessionId, int participantId)
    {
        var session = await _dbSet
            .Include(s => s.Course)
            .Include(s => s.Participants)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            return false;

        // Check if participant is already enrolled
        if (session.Participants.Any(p => p.Id == participantId))
            return false;

        // Check capacity
        if (session.Participants.Count >= session.Course.MaxCapacity)
            return false;

        var participant = await _context.Participants.FindAsync(participantId);
        if (participant == null)
            return false;

        session.Participants.Add(participant);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveParticipantFromSessionAsync(int sessionId, int participantId)
    {
        var session = await _dbSet
            .Include(s => s.Participants)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            return false;

        var participant = session.Participants.FirstOrDefault(p => p.Id == participantId);
        if (participant == null)
            return false;

        session.Participants.Remove(participant);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> GetParticipantCountAsync(int sessionId)
    {
        return await _dbSet
            .Where(s => s.Id == sessionId)
            .Select(s => s.Participants.Count)
            .FirstOrDefaultAsync();
    }
}
