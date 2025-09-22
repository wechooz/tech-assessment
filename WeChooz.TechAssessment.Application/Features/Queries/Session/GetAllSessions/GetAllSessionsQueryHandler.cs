using AutoMapper;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Queries.Session.GetAllSessions;

public class GetAllSessionsQueryHandler(ISessionRepository sessionRepository, IMapper mapper, IDistributedCache cache)
    : IRequestHandler<GetAllSessionsQuery, IEnumerable<SessionDto>>
{
    private const string CACHE_KEY = "sessions:all";
    private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(10);

    public async Task<IEnumerable<SessionDto>> Handle(GetAllSessionsQuery request, CancellationToken cancellationToken)
    {
        var cachedData = await cache.GetStringAsync(CACHE_KEY, cancellationToken);
        if (!string.IsNullOrEmpty(cachedData))
        {
            var cachedSessions = JsonSerializer.Deserialize<IEnumerable<SessionDto>>(cachedData);
            if (cachedSessions != null)
                return cachedSessions;
        }

        var sessions = await sessionRepository.GetAllAsync();
        var sessionDtos = mapper.Map<IEnumerable<SessionDto>>(sessions);

        var serializedData = JsonSerializer.Serialize(sessionDtos);
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = CacheExpiration
        };
        await cache.SetStringAsync(CACHE_KEY, serializedData, cacheOptions, cancellationToken);

        return sessionDtos;
    }
}