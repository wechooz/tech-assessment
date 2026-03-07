using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Application.Interfaces;

public interface ISessionService
{
    Task<IReadOnlyList<Session>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PagedResult<Session>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Session>> GetFilteredAsync(TargetAudience? targetAudience, DeliveryMode? deliveryMode, DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default);
    Task<PagedResult<Session>> GetPagedFilteredAsync(TargetAudience? targetAudience, DeliveryMode? deliveryMode, DateTime? fromDate, DateTime? toDate, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Session?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Session> CreateAsync(CreateSessionInput input, CancellationToken cancellationToken = default);
    Task<Session?> UpdateAsync(Guid id, UpdateSessionInput input, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
