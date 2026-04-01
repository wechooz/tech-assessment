using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Core.Domain.Entities;
using WeChooz.TechAssessment.Core.Domain.Interfaces;
using WeChooz.TechAssessment.Infrastructure.Data;

namespace WeChooz.TechAssessment.Infrastructure.Repositories;

public class CoursRepository : ICoursRepository
{
    private readonly FormationDbContext _context;

    public CoursRepository(FormationDbContext context) => _context = context;

    public async Task<IEnumerable<Cours>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Cours
            .AsNoTracking()
            .OrderBy(c => c.Nom)
            .ToListAsync(cancellationToken);

    public async Task<Cours?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Cours
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task AddAsync(Cours cours, CancellationToken cancellationToken = default)
    {
        cours.Id = Guid.NewGuid();
        await _context.Cours.AddAsync(cours, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Cours cours, CancellationToken cancellationToken = default)
    {
        _context.Entry(cours).State = EntityState.Modified;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Cours.FindAsync([id], cancellationToken);
        if (entity is not null)
        {
            _context.Cours.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
