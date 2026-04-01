using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Core.Domain.Entities;
using WeChooz.TechAssessment.Core.Domain.Interfaces;
using WeChooz.TechAssessment.Infrastructure.Data;

namespace WeChooz.TechAssessment.Infrastructure.Repositories;

public class ParticipantRepository : IParticipantRepository
{
    private readonly FormationDbContext _context;

    public ParticipantRepository(FormationDbContext context) => _context = context;

    public async Task<IEnumerable<Participant>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken = default)
        => await _context.Participants
            .AsNoTracking()
            .Where(p => p.SessionId == sessionId)
            .OrderBy(p => p.Nom).ThenBy(p => p.Prenom)
            .ToListAsync(cancellationToken);

    public async Task<Participant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Participants
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task AddAsync(Participant participant, CancellationToken cancellationToken = default)
    {
        participant.Id = Guid.NewGuid();
        await _context.Participants.AddAsync(participant, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Participant participant, CancellationToken cancellationToken = default)
    {
        _context.Entry(participant).State = EntityState.Modified;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Participants.FindAsync([id], cancellationToken);
        if (entity is not null)
        {
            _context.Participants.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
