using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Domain.Entities;

namespace WeChooz.TechAssessment.Application.Interfaces;

public interface ICourseService
{
    Task<IReadOnlyList<Course>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PagedResult<Course>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Course?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Course> CreateAsync(CreateCourseInput input, CancellationToken cancellationToken = default);
    Task<Course?> UpdateAsync(Guid id, UpdateCourseInput input, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
