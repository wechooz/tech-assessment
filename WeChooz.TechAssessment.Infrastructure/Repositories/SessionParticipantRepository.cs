using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.IRepositories;
using WeChooz.TechAssessment.Infrastructure.Persistance;

namespace WeChooz.TechAssessment.Infrastructure.Repositories;

public class SessionParticipantRepository(ApplicationDbContext context) : BaseRepository<SessionParticipant>(context), ISessionParticipantRepository
{
    public async Task<SessionParticipant?> GetBySessionAndParticipantAsync(Guid sessionId, Guid participantId) =>
        await _context.SessionParticipants
            .Include(sp => sp.Session)
            .Include(sp => sp.Participant)
            .FirstOrDefaultAsync(sp => sp.SessionId == sessionId && sp.ParticipantId == participantId);

    public async Task<IEnumerable<SessionParticipant>> GetBySessionIdAsync(Guid sessionId) =>
        await _context.SessionParticipants
            .Include(sp => sp.Participant)
            .Include(sp => sp.Session)
            .Where(sp => sp.SessionId == sessionId)
            .ToListAsync();

    public async Task<bool> HasActiveSessionsAsync(Guid participantId) =>
        await _context.SessionParticipants.AnyAsync(sp => sp.ParticipantId == participantId);
}
