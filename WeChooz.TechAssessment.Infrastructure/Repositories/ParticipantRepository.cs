using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Infrastructure.Persistence;

namespace WeChooz.TechAssessment.Infrastructure.Repositories;

public sealed class ParticipantRepository : IParticipantRepository
{
    private readonly FormationDbContext _context;

    public ParticipantRepository(FormationDbContext context)
    {
        _context = context;
    }

    public async Task<Participant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Participants.FindAsync([id], cancellationToken);

    public async Task<int> CountBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken = default) =>
        await _context.Participants
            .CountAsync(p => p.SessionId == sessionId, cancellationToken);

    public async Task<IReadOnlyList<Participant>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken = default) =>
        await _context.Participants
            .AsNoTracking()
            .Where(p => p.SessionId == sessionId)
            .ToListAsync(cancellationToken);

    public async Task<Participant> AddAsync(Participant participant, CancellationToken cancellationToken = default)
    {
        await _context.Participants.AddAsync(participant, cancellationToken);
        return participant;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var participant = await _context.Participants.FindAsync([id], cancellationToken);
        if (participant is not null)
            _context.Participants.Remove(participant);
    }
}
