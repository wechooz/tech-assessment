using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Core.Domain.Entities;
using WeChooz.TechAssessment.Core.Domain.Interfaces;
using WeChooz.TechAssessment.Infrastructure.Data;

namespace WeChooz.TechAssessment.Infrastructure.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly FormationDbContext _context;

    public SessionRepository(FormationDbContext context) => _context = context;

    public async Task<IEnumerable<Session>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Sessions
            .AsNoTracking()
            .Include(s => s.Cours)
            .Include(s => s.Participants)
            .OrderBy(s => s.DateDebut)
            .ToListAsync(cancellationToken);

    public async Task<Session?> GetByIdWithParticipantsAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Sessions
            .AsNoTracking()
            .Include(s => s.Cours)
            .Include(s => s.Participants)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task AddAsync(Session session, CancellationToken cancellationToken = default)
    {
        session.Id = Guid.NewGuid();
        await _context.Sessions.AddAsync(session, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Session session, CancellationToken cancellationToken = default)
    {
        _context.Entry(session).State = EntityState.Modified;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Sessions.FindAsync([id], cancellationToken);
        if (entity is not null)
        {
            _context.Sessions.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
