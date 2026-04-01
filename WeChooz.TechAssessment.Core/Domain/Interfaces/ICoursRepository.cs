using WeChooz.TechAssessment.Core.Domain.Entities;

namespace WeChooz.TechAssessment.Core.Domain.Interfaces;

public interface ICoursRepository
{
    Task<IEnumerable<Cours>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Cours?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Cours cours, CancellationToken cancellationToken = default);
    Task UpdateAsync(Cours cours, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
