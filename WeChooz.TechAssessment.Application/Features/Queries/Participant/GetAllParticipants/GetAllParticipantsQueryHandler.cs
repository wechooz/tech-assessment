using AutoMapper;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Queries.Participant.GetAllParticipants;

public class GetAllParticipantsQueryHandler(IParticipantRepository participantRepository, IMapper mapper, IDistributedCache cache)
    : IRequestHandler<GetAllParticipantsQuery, IEnumerable<ParticipantDto>>
{
    private const string CACHE_KEY = "participants:all";
    private static readonly TimeSpan CacheExpiration = TimeSpan.FromSeconds(10);

    public async Task<IEnumerable<ParticipantDto>> Handle(GetAllParticipantsQuery request, CancellationToken cancellationToken)
    {
        var cachedData = await cache.GetStringAsync(CACHE_KEY, cancellationToken);
        if (!string.IsNullOrEmpty(cachedData))
        {
            var cachedParticipants = JsonSerializer.Deserialize<IEnumerable<ParticipantDto>>(cachedData);
            if (cachedParticipants != null)
                return cachedParticipants;
        }

        var participants = await participantRepository.GetAllAsync();
        var participantDtos = mapper.Map<IEnumerable<ParticipantDto>>(participants);

        var serializedData = JsonSerializer.Serialize(participantDtos);
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = CacheExpiration
        };
        await cache.SetStringAsync(CACHE_KEY, serializedData, cacheOptions, cancellationToken);

        return participantDtos;
    }
}