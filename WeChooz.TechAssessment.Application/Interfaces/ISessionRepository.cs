using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Application.Interfaces;

public interface ISessionRepository
{
    Task<Session?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Session?> GetByIdWithCourseAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Session>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Session>> GetAllWithCourseAsync(CancellationToken cancellationToken = default);
    Task<PagedResult<Session>> GetPagedWithCourseAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Session>> GetAllWithCourseFilteredAsync(TargetAudience? targetAudience, DeliveryMode? deliveryMode, DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default);
    Task<PagedResult<Session>> GetPagedWithCourseFilteredAsync(TargetAudience? targetAudience, DeliveryMode? deliveryMode, DateTime? fromDate, DateTime? toDate, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Session>> GetByCourseIdAsync(Guid courseId, CancellationToken cancellationToken = default);
    Task<Session> AddAsync(Session session, CancellationToken cancellationToken = default);
    Task UpdateAsync(Session session, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
