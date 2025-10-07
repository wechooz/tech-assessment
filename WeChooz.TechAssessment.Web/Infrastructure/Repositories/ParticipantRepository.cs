using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.Infrastructure.Data;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories;

public class ParticipantRepository : BaseRepository<Participant>, IParticipantRepository
{
    public ParticipantRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<Participant?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .FirstOrDefaultAsync(p => p.Email == email);
    }

    public async Task<Participant?> GetWithSessionsAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Sessions
                .OrderBy(s => s.StartDate))
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Participant>> GetBySessionIdAsync(int sessionId)
    {
        return await _dbSet
            .Where(p => p.Sessions.Any(s => s.Id == sessionId))
            .OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName)
            .ToListAsync();
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _dbSet.AnyAsync(p => p.Email == email);
    }
}
