namespace WeChooz.TechAssessment.Application.Services;

public interface ICacheInvalidationService
{

    Task InvalidateSessionCacheAsync(CancellationToken cancellationToken = default);

    Task InvalidateParticipantCacheAsync(CancellationToken cancellationToken = default);

    Task InvalidateCourseCacheAsync(CancellationToken cancellationToken = default);

    Task InvalidateCacheByPatternAsync(string pattern, CancellationToken cancellationToken = default);

    Task InvalidateCacheKeyAsync(string key, CancellationToken cancellationToken = default);
}